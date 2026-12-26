using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Didit.Internal
{
    /// <summary>Sends <see cref="ApiRequest"/>s: authentication headers, retries, timeouts, errors and logging.</summary>
    internal sealed class HttpPipeline
    {
        private const string ApplicationPrefix = "/v3/organization/{organization_id}/application/{application_id}/";
        private static readonly TimeSpan MaxRetryAfter = TimeSpan.FromSeconds(60);
        private static readonly TimeSpan MaxBackoff = TimeSpan.FromSeconds(8);
        private static readonly TimeSpan InitialBackoff = TimeSpan.FromSeconds(0.5);
        private static readonly string[] RequestIdHeaders = { "x-request-id", "request-id", "x-amzn-requestid" };
        private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> EmptyHeaders =
            new ReadOnlyDictionary<string, IReadOnlyList<string>>(
                new Dictionary<string, IReadOnlyList<string>>(0, StringComparer.OrdinalIgnoreCase));
        private static readonly Action<string> WriteToConsoleError = static line => Console.Error.WriteLine(line);

        private readonly DiditClientOptions _options;
        private readonly HttpClient _httpClient;
        private readonly string _baseUrlPrefix;
        private readonly string _accountBaseUrlPrefix;
        private readonly KeyValuePair<string, string>[] _defaultHeaders;
        private readonly Action<string>? _logger;

        public HttpPipeline(DiditClientOptions options, HttpClient httpClient)
            : this(options, httpClient, DebugFromEnvironment)
        {
        }

        internal HttpPipeline(DiditClientOptions options, HttpClient httpClient, bool debugFromEnvironment)
        {
            _options = options;
            _httpClient = httpClient;
            _baseUrlPrefix = options.BaseUrl.GetLeftPart(UriPartial.Path).TrimEnd('/');
            _accountBaseUrlPrefix = options.AccountBaseUrl.GetLeftPart(UriPartial.Path).TrimEnd('/');
            _logger = options.Logger ?? (debugFromEnvironment ? WriteToConsoleError : null);

            if (options.DefaultHeaders.Count == 0)
            {
                _defaultHeaders = Array.Empty<KeyValuePair<string, string>>();
            }
            else
            {
                var list = new List<KeyValuePair<string, string>>(options.DefaultHeaders.Count);
                foreach (var header in options.DefaultHeaders)
                {
                    if (!IsIdempotencyKeyHeader(header.Key) && !string.Equals(header.Key, "x-api-key", StringComparison.OrdinalIgnoreCase))
                    {
                        list.Add(header);
                    }
                }

                _defaultHeaders = list.Count == 0 ? Array.Empty<KeyValuePair<string, string>>() : list.ToArray();
            }
        }

        /// <summary>Delay between attempts; replaced in tests.</summary>
        internal Func<TimeSpan, CancellationToken, Task> Delay { get; set; } = (delay, token) => Task.Delay(delay, token);

        /// <summary>Jitter source in [0, 1); replaced in tests.</summary>
        internal Func<double> Jitter { get; set; } = SharedRandom.NextDouble;

        /// <summary>Clock used for HTTP-date <c>Retry-After</c> values; replaced in tests.</summary>
        internal Func<DateTimeOffset> UtcNow { get; set; } = () => DateTimeOffset.UtcNow;

        public async Task<DiditResponse<T>> SendJsonAsync<T>(ApiRequest request, RequestOptions? requestOptions, CancellationToken cancellationToken)
        {
            var raw = await SendRawAsync(request, requestOptions, cancellationToken).ConfigureAwait(false);
            return new DiditResponse<T>(raw.Status, raw.Headers, raw.RequestId, raw.Body, ParseJson<T>(raw.Body, raw.RequestId));
        }

        public async Task<DiditResponse> SendNoContentAsync(ApiRequest request, RequestOptions? requestOptions, CancellationToken cancellationToken)
        {
            var raw = await SendRawAsync(request, requestOptions, cancellationToken).ConfigureAwait(false);
            return new DiditResponse(raw.Status, raw.Headers, raw.RequestId, raw.Body);
        }

        public async Task<DiditResponse<BinaryResponse>> SendBinaryAsync(ApiRequest request, RequestOptions? requestOptions, CancellationToken cancellationToken)
        {
            var raw = await SendRawAsync(request, requestOptions, cancellationToken).ConfigureAwait(false);
            var response = new DiditResponse(raw.Status, raw.Headers, raw.RequestId, raw.Body);
            var binary = new BinaryResponse(raw.Body, response.GetHeader("Content-Type"), BinaryResponse.ParseFileName(response.GetHeader("Content-Disposition")));
            return new DiditResponse<BinaryResponse>(response, binary);
        }

        public async Task<DiditResponse<Page<T>>> SendPageAsync<T>(ApiRequest request, RequestOptions? requestOptions, CancellationToken cancellationToken)
        {
            var raw = await SendRawAsync(request, requestOptions, cancellationToken).ConfigureAwait(false);
            var body = ParseJson<PageBody<T>>(raw.Body, raw.RequestId) ?? new PageBody<T>();
            var page = new Page<T>(body, async (next, token) =>
            {
                var nextRequest = request.WithAbsoluteUrl(ResolvePageUrl(next, request.Host, requestOptions));
                var response = await SendPageAsync<T>(nextRequest, requestOptions, token).ConfigureAwait(false);
                return response.Data;
            });
            return new DiditResponse<Page<T>>(raw.Status, raw.Headers, raw.RequestId, raw.Body, page);
        }

        internal static T ParseJson<T>(byte[] body, string? requestId)
        {
            if (body.Length == 0)
            {
                return default!;
            }

            try
            {
                return JsonSupport.Deserialize<T>(body)!;
            }
            catch (JsonException ex)
            {
                throw new DiditException(
                    $"Could not parse the response as {typeof(T).Name}: {ex.Message}" + (requestId is null ? string.Empty : $" (request id {requestId})"),
                    ex);
            }
        }

        public Task<DiditResponse> SendAsync(ApiRequest request, RequestOptions? requestOptions, CancellationToken cancellationToken) =>
            SendNoContentAsync(request, requestOptions, cancellationToken);

        private async ValueTask<RawHttpResult> SendRawAsync(ApiRequest request, RequestOptions? requestOptions, CancellationToken cancellationToken)
        {
            var settings = Resolve(request, requestOptions);
            var idempotencyKey = ResolveIdempotencyKey(request.Method, requestOptions);
            var retriable = IsIdempotent(request.Method) || (idempotencyKey is not null && IsKeyRetriable(request.Method));
            var url = BuildUrl(request, in settings);
            var maxRetries = Math.Max(0, requestOptions?.MaxRetries ?? _options.MaxRetries);
            var timeout = requestOptions?.Timeout ?? _options.Timeout;
            var logger = _logger;
            var hasTimeout = timeout > TimeSpan.Zero && timeout != Timeout.InfiniteTimeSpan;

            for (var attempt = 0; ; attempt++)
            {
                var canRetry = attempt < maxRetries;
                var started = logger is null ? null : Stopwatch.StartNew();
                CancellationTokenSource? timeoutSource = null;
                CancellationToken attemptToken;
                if (hasTimeout)
                {
                    if (cancellationToken.CanBeCanceled)
                    {
                        timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                        timeoutSource.CancelAfter(timeout);
                    }
                    else
                    {
                        timeoutSource = new CancellationTokenSource(timeout);
                    }

                    attemptToken = timeoutSource.Token;
                }
                else
                {
                    attemptToken = cancellationToken;
                }

                HttpResponseMessage response;
                byte[] body;
                try
                {
                    using var _ = timeoutSource;
                    using var message = BuildMessageSync(request, url, in settings, requestOptions, idempotencyKey, out var pendingBody);
                    if (pendingBody is not null)
                    {
                        message.Content = await pendingBody.CreateContentAsync(attemptToken).ConfigureAwait(false);
                    }

                    response = await _httpClient.SendAsync(message, HttpCompletionOption.ResponseHeadersRead, attemptToken).ConfigureAwait(false);
                    try
                    {
                        body = await ResponseBody.ReadAsync(response, attemptToken).ConfigureAwait(false);
                    }
                    catch
                    {
                        response.Dispose();
                        throw;
                    }
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (OperationCanceledException ex)
                {
                    logger?.Invoke($"didit: {request.Method} {url.AbsolutePath} timed out after {started!.ElapsedMilliseconds} ms (attempt {attempt + 1})");
                    if (canRetry && retriable && (request.Body?.CanReplay ?? true))
                    {
                        await Delay(Backoff(attempt), cancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    throw new ApiTimeoutException($"Request timed out: {request.Method} {url.AbsolutePath}.", ex);
                }
                catch (HttpRequestException ex)
                {
                    var beforeSend = FailedBeforeSending(ex);
                    logger?.Invoke($"didit: {request.Method} {url.AbsolutePath} connection error after {started!.ElapsedMilliseconds} ms (attempt {attempt + 1})");
                    if (canRetry && (retriable || beforeSend) && (request.Body?.CanReplay ?? true))
                    {
                        await Delay(Backoff(attempt), cancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    throw new ApiConnectionException($"Connection error: {request.Method} {url.AbsolutePath}: {ErrorFactory.Redact(ErrorFactory.Redact(ex.Message, settings.ApiKey), settings.AccountToken)}", ex);
                }

                using (response)
                {
                    var status = (int)response.StatusCode;
                    var headers = CollectHeaders(response);
                    var requestId = headers.Count == 0 ? null : FindRequestId(headers);
                    if (logger is not null)
                    {
                        var safeId = ErrorFactory.Redact(ErrorFactory.Redact(requestId ?? "-", settings.ApiKey), settings.AccountToken);
                        logger($"didit: {request.Method} {url.AbsolutePath} -> {status} in {started!.ElapsedMilliseconds} ms (request id {safeId})");
                    }

                    if (status >= 200 && status < 300)
                    {
                        return new RawHttpResult(status, headers, requestId, body);
                    }

                    if (canRetry && (ShouldRetryStatus(request.Method, status, idempotencyKey is not null) || (idempotencyKey is not null && IsInProgressConflict(status, body))))
                    {
                        await Delay(RetryDelay(attempt, headers), cancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    throw ErrorFactory.CreateStatusException(status, response.ReasonPhrase, body, headers, requestId, settings.ApiKey, settings.AccountToken);
                }
            }
        }

        internal static bool IsIdempotent(HttpMethod method) =>
            method == HttpMethod.Get || method == HttpMethod.Head || method == HttpMethod.Put || method == HttpMethod.Delete || method == HttpMethod.Options;

        /// <summary>A POST or PATCH that carries an Idempotency-Key is safe to repeat, so it follows the GET rule.</summary>
        internal static bool IsKeyRetriable(HttpMethod method) => method == HttpMethods.Post || method == HttpMethods.Patch;

        internal static bool ShouldRetryStatus(HttpMethod method, int status, bool hasIdempotencyKey = false)
        {
            if (status == 429)
            {
                return true;
            }

            return (IsIdempotent(method) || (hasIdempotencyKey && IsKeyRetriable(method))) && (status == 408 || status >= 500);
        }

        /// <summary>A 409 whose JSON body has <c>"code": "idempotency_key_in_progress"</c>.</summary>
        internal static bool IsInProgressConflict(int status, byte[] body)
        {
            if (status != 409 || body.Length == 0)
            {
                return false;
            }

            try
            {
                using var document = JsonDocument.Parse(body);
                return document.RootElement.ValueKind == JsonValueKind.Object
                    && document.RootElement.TryGetProperty("code", out var code)
                    && code.ValueKind == JsonValueKind.String
                    && code.GetString() == "idempotency_key_in_progress";
            }
            catch (JsonException)
            {
                return false;
            }
        }

        private const string IdempotencyKeyHeader = "Idempotency-Key";

        /// <summary>
        /// The effective key of one request: the <see cref="RequestOptions.IdempotencyKey"/> option, else a per-request raw header
        /// named <c>Idempotency-Key</c> (any casing). A client-wide default header of that name never counts. The effective key must
        /// be 1 to 255 printable ASCII characters that neither start nor end with a space (otherwise <see cref="ConfigurationException"/> is thrown before a request is sent) and is sent
        /// only on POST, PUT, PATCH and DELETE (explicit allow-list); on any other method it is dropped and <c>null</c> is returned.
        /// </summary>
        private static string? ResolveIdempotencyKey(HttpMethod method, RequestOptions? requestOptions)
        {
            var key = requestOptions?.IdempotencyKey;
            if (key is null && requestOptions?.Headers is not null)
            {
                foreach (var header in requestOptions.Headers)
                {
                    if (string.Equals(header.Key, IdempotencyKeyHeader, StringComparison.OrdinalIgnoreCase))
                    {
                        key = header.Value ?? string.Empty;
                    }
                }
            }

            if (key is null)
            {
                return null;
            }

            if (!IsValidIdempotencyKey(key))
            {
                throw new ConfigurationException("The Idempotency-Key must be 1 to 255 printable ASCII characters that neither start nor end with a space.");
            }

            return method == HttpMethods.Post || method == HttpMethods.Put || method == HttpMethods.Patch || method == HttpMethods.Delete ? key : null;
        }

        /// <summary>
        /// Whether a key is 1 to 255 printable ASCII characters (space to <c>~</c>) that neither start nor end with a space: it travels as an HTTP header value that the server trims.
        /// </summary>
        private static bool IsValidIdempotencyKey(string key)
        {
            if (key.Length < 1 || key.Length > 255 || key[0] == ' ' || key[key.Length - 1] == ' ')
            {
                return false;
            }

            foreach (var c in key)
            {
                if (c < ' ' || c > '~')
                {
                    return false;
                }
            }

            return true;
        }

        internal TimeSpan Backoff(int attempt)
        {
            var cap = Math.Min(MaxBackoff.Ticks, InitialBackoff.Ticks * Math.Pow(2, attempt));
            return TimeSpan.FromTicks((long)(cap * Jitter()));
        }

        internal TimeSpan RetryDelay(int attempt, IReadOnlyDictionary<string, IReadOnlyList<string>> headers)
        {
            if (headers.TryGetValue("Retry-After", out var values) && values.Count > 0)
            {
                var value = values[0].Trim();
                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) && seconds >= 0)
                {
                    return seconds >= MaxRetryAfter.TotalSeconds ? MaxRetryAfter : TimeSpan.FromSeconds(seconds);
                }

                if (DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date))
                {
                    var wait = date - UtcNow();
                    if (wait < TimeSpan.Zero)
                    {
                        return TimeSpan.Zero;
                    }

                    return wait > MaxRetryAfter ? MaxRetryAfter : wait;
                }
            }

            return Backoff(attempt);
        }

        internal static bool FailedBeforeSending(HttpRequestException exception)
        {
#if NET8_0_OR_GREATER
            switch (exception.HttpRequestError)
            {
                case HttpRequestError.NameResolutionError:
                case HttpRequestError.ConnectionError:
                case HttpRequestError.SecureConnectionError:
                case HttpRequestError.ProxyTunnelError:
                    return true;
            }
#endif
            for (Exception? inner = exception.InnerException; inner is not null; inner = inner.InnerException)
            {
                if (inner is SocketException socket)
                {
                    switch (socket.SocketErrorCode)
                    {
                        case SocketError.ConnectionRefused:
                        case SocketError.HostNotFound:
                        case SocketError.HostUnreachable:
                        case SocketError.NetworkUnreachable:
                        case SocketError.NoData:
                        case SocketError.TryAgain:
                        case SocketError.AddressNotAvailable:
                            return true;
                    }
                }
            }

            return false;
        }

        private Uri ResolvePageUrl(string next, ApiHost host, RequestOptions? requestOptions)
        {
            var baseUrl = host == ApiHost.Account
                ? requestOptions?.AccountBaseUrl ?? _options.AccountBaseUrl
                : requestOptions?.BaseUrl ?? _options.BaseUrl;
            if (!Uri.TryCreate(next, UriKind.RelativeOrAbsolute, out var nextUrl))
            {
                throw new DiditException($"The API returned an invalid next page URL.");
            }

            if (!nextUrl.IsAbsoluteUri)
            {
                return new Uri(baseUrl, nextUrl);
            }

            // Only the configured API origin ever receives the API key. A next URL on the same host is accepted with the
            // configured scheme and port (an upstream proxy may report http), anything else is refused.
            var samePort = nextUrl.IsDefaultPort || baseUrl.IsDefaultPort ? nextUrl.IsDefaultPort == baseUrl.IsDefaultPort || nextUrl.Port == baseUrl.Port : nextUrl.Port == baseUrl.Port;
            if (!string.Equals(nextUrl.Host, baseUrl.Host, StringComparison.OrdinalIgnoreCase) || !samePort)
            {
                throw new DiditException($"Refusing to follow a next page URL on another origin ({nextUrl.Scheme}://{nextUrl.Authority}); the API key is only sent to {baseUrl.Scheme}://{baseUrl.Authority}.");
            }

            var builder = new UriBuilder(baseUrl) { Path = nextUrl.AbsolutePath, Query = nextUrl.Query.TrimStart('?') };
            return builder.Uri;
        }

        private ResolvedSettings Resolve(ApiRequest request, RequestOptions? requestOptions)
        {
            var baseUrl = request.Host == ApiHost.Account
                ? requestOptions?.AccountBaseUrl ?? _options.AccountBaseUrl
                : requestOptions?.BaseUrl ?? _options.BaseUrl;
            var baseUrlPrefix = ReferenceEquals(baseUrl, _options.BaseUrl)
                ? _baseUrlPrefix
                : ReferenceEquals(baseUrl, _options.AccountBaseUrl)
                    ? _accountBaseUrlPrefix
                    : baseUrl.GetLeftPart(UriPartial.Path).TrimEnd('/');
            var settings = new ResolvedSettings(
                baseUrl,
                baseUrlPrefix,
                NullIfEmpty(requestOptions?.ApiKey) ?? NullIfEmpty(_options.ApiKey),
                NullIfEmpty(requestOptions?.AccountToken) ?? NullIfEmpty(_options.AccountToken),
                NullIfEmpty(requestOptions?.OrganizationId) ?? NullIfEmpty(_options.OrganizationId),
                NullIfEmpty(requestOptions?.ApplicationId) ?? NullIfEmpty(_options.ApplicationId));

            switch (request.Auth)
            {
                case AuthKind.ApiKey when settings.ApiKey is null:
                    throw new ConfigurationException("No API key. Pass DiditClientOptions.ApiKey or set the DIDIT_API_KEY environment variable.");
                case AuthKind.AccountToken when settings.AccountToken is null:
                    throw new ConfigurationException("This account operation needs DiditClientOptions.AccountToken: the access_token returned by client.Account.LoginAsync or VerifyEmailAsync.");
            }

            if (request.ApplicationScoped && (settings.OrganizationId is null || settings.ApplicationId is null))
            {
                throw new ConfigurationException(
                    "This operation is application-scoped. Set DiditClientOptions.OrganizationId and ApplicationId (or the DIDIT_ORGANIZATION_ID and DIDIT_APPLICATION_ID environment variables).");
            }

            if (request.ApplicationScoped && (PathParameter.IsDotSegment(settings.OrganizationId!) || PathParameter.IsDotSegment(settings.ApplicationId!)))
            {
                throw new ConfigurationException("DiditClientOptions.OrganizationId and ApplicationId must not be '.' or '..'.");
            }

            return settings;
        }

        private static Uri BuildUrl(ApiRequest request, in ResolvedSettings settings)
        {
            if (request.AbsoluteUrl is not null)
            {
                return request.AbsoluteUrl;
            }

            var path = request.Path;
            if (request.ApplicationScoped)
            {
                if (!path.StartsWith(ApplicationPrefix, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException("Application-scoped path without the application prefix: " + path);
                }

                path = "/v3/organization/" + Uri.EscapeDataString(settings.OrganizationId!) + "/application/" + Uri.EscapeDataString(settings.ApplicationId!) + "/" + path.Substring(ApplicationPrefix.Length);
            }

            var uriText = request.HasQuery
                ? settings.BaseUrlPrefix + path + request.Query.Encode()
                : settings.BaseUrlPrefix + path;
            return new Uri(uriText, UriKind.Absolute);
        }

        private HttpRequestMessage BuildMessageSync(
            ApiRequest request,
            Uri url,
            in ResolvedSettings settings,
            RequestOptions? requestOptions,
            string? idempotencyKey,
            out RequestBody? pendingBody)
        {
            pendingBody = null;
            var message = new HttpRequestMessage(request.Method, url);
            try
            {
                var headers = message.Headers;
                headers.TryAddWithoutValidation("User-Agent", UserAgent.Value);
                headers.TryAddWithoutValidation("X-Didit-Client", UserAgent.ClientHeader);
                headers.TryAddWithoutValidation("Accept", "application/json");

                var hasCustomHeaders = false;
                for (var i = 0; i < _defaultHeaders.Length; i++)
                {
                    hasCustomHeaders = true;
                    SetHeader(message, _defaultHeaders[i].Key, _defaultHeaders[i].Value);
                }

                if (requestOptions?.Headers is not null)
                {
                    foreach (var header in requestOptions.Headers)
                    {
                        if (!IsIdempotencyKeyHeader(header.Key))
                        {
                            hasCustomHeaders = true;
                            SetHeader(message, header.Key, header.Value);
                        }
                    }

                    // A key in RequestOptions.Headers is never sent to another API.
                    headers.Remove("x-api-key");
                }

                if (idempotencyKey is not null)
                {
                    headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
                }

                switch (request.Auth)
                {
                    case AuthKind.ApiKey:
                        if (!SameOrigin(url, settings.BaseUrl))
                        {
                            throw new DiditException("Refusing to send the API key to an origin other than the configured base URL.");
                        }

                        headers.TryAddWithoutValidation("x-api-key", settings.ApiKey!);
                        break;
                    case AuthKind.AccountToken:
                        if (hasCustomHeaders)
                        {
                            SetHeader(message, "Authorization", "Bearer " + settings.AccountToken);
                        }
                        else
                        {
                            headers.TryAddWithoutValidation("Authorization", "Bearer " + settings.AccountToken);
                        }

                        break;
                }

                if (request.Body is not null)
                {
                    var syncContent = request.Body.TryCreateContentSync();
                    if (syncContent is not null)
                    {
                        message.Content = syncContent;
                    }
                    else
                    {
                        pendingBody = request.Body;
                    }
                }

                return message;
            }
            catch
            {
                message.Dispose();
                throw;
            }
        }

        private static bool IsIdempotencyKeyHeader(string name) => string.Equals(name, IdempotencyKeyHeader, StringComparison.OrdinalIgnoreCase);

        private static void SetHeader(HttpRequestMessage message, string name, string value)
        {
            message.Headers.Remove(name);
            message.Headers.TryAddWithoutValidation(name, value);
        }

        private static bool SameOrigin(Uri a, Uri b) =>
            string.Equals(a.Scheme, b.Scheme, StringComparison.OrdinalIgnoreCase)
            && string.Equals(a.Host, b.Host, StringComparison.OrdinalIgnoreCase)
            && a.Port == b.Port;

        private static IReadOnlyDictionary<string, IReadOnlyList<string>> CollectHeaders(HttpResponseMessage response)
        {
#if NET8_0_OR_GREATER
            var responseHeaders = response.Headers.NonValidated;
            var contentHeaders = response.Content?.Headers.NonValidated;
            var total = responseHeaders.Count + (contentHeaders?.Count ?? 0);
            if (total == 0)
            {
                return EmptyHeaders;
            }

            var headers = new Dictionary<string, IReadOnlyList<string>>(total, StringComparer.OrdinalIgnoreCase);
            foreach (var header in responseHeaders)
            {
                headers[header.Key] = ToValues(header.Value);
            }

            if (contentHeaders is { } content)
            {
                foreach (var header in content)
                {
                    headers[header.Key] = ToValues(header.Value);
                }
            }

            return headers;

            static IReadOnlyList<string> ToValues(System.Net.Http.Headers.HeaderStringValues values)
            {
                if (values.Count == 1)
                {
                    foreach (var single in values)
                    {
                        return new[] { single };
                    }
                }

                var result = new string[values.Count];
                var index = 0;
                foreach (var item in values)
                {
                    result[index++] = item;
                }

                return result;
            }
#else
            Dictionary<string, IReadOnlyList<string>>? headers = null;
            foreach (var header in response.Headers)
            {
                (headers ??= new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase))[header.Key] = header.Value.ToArray();
            }

            if (response.Content is not null)
            {
                foreach (var header in response.Content.Headers)
                {
                    (headers ??= new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase))[header.Key] = header.Value.ToArray();
                }
            }

            return headers ?? EmptyHeaders;
#endif
        }

        private static string? FindRequestId(IReadOnlyDictionary<string, IReadOnlyList<string>> headers)
        {
            foreach (var name in RequestIdHeaders)
            {
                if (headers.TryGetValue(name, out var values) && values.Count > 0 && values[0].Length > 0)
                {
                    return values[0];
                }
            }

            return null;
        }

        private static readonly bool DebugFromEnvironment =
            string.Equals(Environment.GetEnvironmentVariable("DIDIT_LOG"), "debug", StringComparison.OrdinalIgnoreCase);

        private static string? NullIfEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;

        private readonly struct RawHttpResult
        {
            public RawHttpResult(int status, IReadOnlyDictionary<string, IReadOnlyList<string>> headers, string? requestId, byte[] body)
            {
                Status = status;
                Headers = headers;
                RequestId = requestId;
                Body = body;
            }

            public int Status { get; }

            public IReadOnlyDictionary<string, IReadOnlyList<string>> Headers { get; }

            public string? RequestId { get; }

            public byte[] Body { get; }
        }

        private readonly struct ResolvedSettings
        {
            public ResolvedSettings(Uri baseUrl, string baseUrlPrefix, string? apiKey, string? accountToken, string? organizationId, string? applicationId)
            {
                BaseUrl = baseUrl;
                BaseUrlPrefix = baseUrlPrefix;
                ApiKey = apiKey;
                AccountToken = accountToken;
                OrganizationId = organizationId;
                ApplicationId = applicationId;
            }

            public Uri BaseUrl { get; }

            public string BaseUrlPrefix { get; }

            public string? ApiKey { get; }

            public string? AccountToken { get; }

            public string? OrganizationId { get; }

            public string? ApplicationId { get; }
        }

        private static class SharedRandom
        {
            private static readonly object Gate = new();
            private static readonly Random Random = new();

            public static double NextDouble()
            {
                lock (Gate)
                {
                    return Random.NextDouble();
                }
            }
        }
    }
}
