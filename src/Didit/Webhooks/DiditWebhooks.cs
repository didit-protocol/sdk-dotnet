using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Didit.Internal;

namespace Didit
{
    /// <summary>
    /// Verifies Didit webhook deliveries and parses them into typed events. Framework independent: pass the raw body,
    /// the request headers and your webhook secret (or several during a rotation).
    /// </summary>
    /// <remarks>
    /// A delivery is accepted when its <c>timestamp</c> is within the tolerance of the current time and one of
    /// <c>X-Signature</c> (HMAC-SHA256 of the raw body), <c>X-Signature-V2</c> (HMAC-SHA256 of the canonical JSON) or their
    /// <c>-Previous</c> variants matches one of the secrets. The deprecated <c>X-Signature-Simple</c> counts only when
    /// <c>allowSimple</c> is <c>true</c>, and then <see cref="DiditEvent.IsBodyAuthenticated"/> is <c>false</c>.
    /// </remarks>
    public static class DiditWebhooks
    {
        /// <summary>How far the delivery's <c>timestamp</c> may be from the current time: 300 seconds.</summary>
        public static readonly TimeSpan DefaultTolerance = TimeSpan.FromSeconds(300);

        internal const string SignatureHeader = "X-Signature";
        internal const string SignatureV2Header = "X-Signature-V2";
        internal const string SignatureSimpleHeader = "X-Signature-Simple";
        internal const string SignaturePreviousHeader = "X-Signature-Previous";
        internal const string SignatureV2PreviousHeader = "X-Signature-V2-Previous";
        internal const string SignatureSimplePreviousHeader = "X-Signature-Simple-Previous";
        internal const string TimestampHeader = "X-Timestamp";

        private const long UnixEpochTicks = 621355968000000000L;

        /// <summary>Verifies a webhook delivery and returns its typed event.</summary>
        /// <param name="rawBody">The request body exactly as received, decoded as UTF-8.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secret">The webhook secret of the destination.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">The secret is null or empty.</exception>
        public static DiditEvent Verify(string rawBody, IEnumerable<KeyValuePair<string, string>> headers, string secret, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            RequireSecret(secret);
            var lookup = ExtractHeaders(headers);
            return VerifyStringSingle(NotNull(rawBody, nameof(rawBody)), in lookup, null, secret, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>Verifies a webhook delivery against any of several secrets (during a rotation) and returns its typed event.</summary>
        /// <param name="rawBody">The request body exactly as received, decoded as UTF-8.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secrets">The webhook secrets to accept, for example the new and the old one during a rotation.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, or one of them is null or empty.</exception>
        public static DiditEvent Verify(string rawBody, IEnumerable<KeyValuePair<string, string>> headers, IEnumerable<string> secrets, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            var secretList = ToSecretList(secrets);
            var lookup = ExtractHeaders(headers);
            return VerifyCoreMultiple(Utf8(rawBody, nameof(rawBody)), null, in lookup, null, secretList, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>Verifies a webhook delivery and returns its typed event.</summary>
        /// <param name="rawBody">The request body exactly as received, decoded as UTF-8.</param>
        /// <param name="getHeader">
        /// Returns the value of a request header, or <c>null</c> when it is absent. In ASP.NET Core:
        /// <c>name =&gt; request.Headers[name].FirstOrDefault()</c>.
        /// </param>
        /// <param name="secret">The webhook secret of the destination.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">The secret is null or empty.</exception>
        public static DiditEvent Verify(string rawBody, Func<string, string?> getHeader, string secret, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            RequireSecret(secret);
            var empty = default(WebhookHeaders);
            return VerifyStringSingle(NotNull(rawBody, nameof(rawBody)), in empty, NotNull(getHeader, nameof(getHeader)), secret, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>Verifies a webhook delivery against any of several secrets (during a rotation) and returns its typed event.</summary>
        /// <param name="rawBody">The request body exactly as received, decoded as UTF-8.</param>
        /// <param name="getHeader">
        /// Returns the value of a request header, or <c>null</c> when it is absent. In ASP.NET Core:
        /// <c>name =&gt; request.Headers[name].FirstOrDefault()</c>.
        /// </param>
        /// <param name="secrets">The webhook secrets to accept, for example the new and the old one during a rotation.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, or one of them is null or empty.</exception>
        public static DiditEvent Verify(string rawBody, Func<string, string?> getHeader, IEnumerable<string> secrets, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            var secretList = ToSecretList(secrets);
            var empty = default(WebhookHeaders);
            return VerifyCoreMultiple(Utf8(rawBody, nameof(rawBody)), null, in empty, NotNull(getHeader, nameof(getHeader)), secretList, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>Verifies a webhook delivery and returns its typed event.</summary>
        /// <param name="rawBody">The request body bytes exactly as received.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secret">The webhook secret of the destination.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">The secret is null or empty.</exception>
        public static DiditEvent Verify(byte[] rawBody, IEnumerable<KeyValuePair<string, string>> headers, string secret, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            RequireSecret(secret);
            var lookup = ExtractHeaders(headers);
            return VerifyCoreSingle(NotNull(rawBody, nameof(rawBody)), null, in lookup, null, secret, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>Verifies a webhook delivery against any of several secrets (during a rotation) and returns its typed event.</summary>
        /// <param name="rawBody">The request body bytes exactly as received.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secrets">The webhook secrets to accept, for example the new and the old one during a rotation.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, or one of them is null or empty.</exception>
        public static DiditEvent Verify(byte[] rawBody, IEnumerable<KeyValuePair<string, string>> headers, IEnumerable<string> secrets, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            var secretList = ToSecretList(secrets);
            var lookup = ExtractHeaders(headers);
            return VerifyCoreMultiple(NotNull(rawBody, nameof(rawBody)), null, in lookup, null, secretList, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>Verifies a webhook delivery and returns its typed event.</summary>
        /// <param name="rawBody">The request body bytes exactly as received.</param>
        /// <param name="getHeader">
        /// Returns the value of a request header, or <c>null</c> when it is absent. In ASP.NET Core:
        /// <c>name =&gt; request.Headers[name].FirstOrDefault()</c>.
        /// </param>
        /// <param name="secret">The webhook secret of the destination.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">The secret is null or empty.</exception>
        public static DiditEvent Verify(byte[] rawBody, Func<string, string?> getHeader, string secret, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            RequireSecret(secret);
            var empty = default(WebhookHeaders);
            return VerifyCoreSingle(NotNull(rawBody, nameof(rawBody)), null, in empty, NotNull(getHeader, nameof(getHeader)), secret, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>Verifies a webhook delivery against any of several secrets (during a rotation) and returns its typed event.</summary>
        /// <param name="rawBody">The request body bytes exactly as received.</param>
        /// <param name="getHeader">
        /// Returns the value of a request header, or <c>null</c> when it is absent. In ASP.NET Core:
        /// <c>name =&gt; request.Headers[name].FirstOrDefault()</c>.
        /// </param>
        /// <param name="secrets">The webhook secrets to accept, for example the new and the old one during a rotation.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, or one of them is null or empty.</exception>
        public static DiditEvent Verify(byte[] rawBody, Func<string, string?> getHeader, IEnumerable<string> secrets, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            var secretList = ToSecretList(secrets);
            var empty = default(WebhookHeaders);
            return VerifyCoreMultiple(NotNull(rawBody, nameof(rawBody)), null, in empty, NotNull(getHeader, nameof(getHeader)), secretList, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>
        /// Verifies a webhook delivery from its already parsed JSON body, for frameworks that do not expose the raw body.
        /// Only <c>X-Signature-V2</c> (and <c>X-Signature-V2-Previous</c>) can be checked, plus <c>X-Signature-Simple</c> when
        /// <paramref name="allowSimple"/> is <c>true</c>. Prefer <c>Verify</c> with the raw body when you have it.
        /// </summary>
        /// <param name="payload">The parsed request body.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secret">The webhook secret of the destination.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">The secret is null or empty.</exception>
        public static DiditEvent VerifyParsed(JsonElement payload, IEnumerable<KeyValuePair<string, string>> headers, string secret, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            RequireSecret(secret);
            var lookup = ExtractHeaders(headers);
            return VerifyCoreSingle(null, payload, in lookup, null, secret, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>
        /// Verifies a webhook delivery from its already parsed JSON body against any of several secrets. Only
        /// <c>X-Signature-V2</c> (and <c>X-Signature-V2-Previous</c>) can be checked, plus <c>X-Signature-Simple</c> when
        /// <paramref name="allowSimple"/> is <c>true</c>.
        /// </summary>
        /// <param name="payload">The parsed request body.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secrets">The webhook secrets to accept, for example the new and the old one during a rotation.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, or one of them is null or empty.</exception>
        public static DiditEvent VerifyParsed(JsonElement payload, IEnumerable<KeyValuePair<string, string>> headers, IEnumerable<string> secrets, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            var secretList = ToSecretList(secrets);
            var lookup = ExtractHeaders(headers);
            return VerifyCoreMultiple(null, payload, in lookup, null, secretList, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>
        /// Verifies a webhook delivery from its already parsed JSON body. Only <c>X-Signature-V2</c> (and
        /// <c>X-Signature-V2-Previous</c>) can be checked, plus <c>X-Signature-Simple</c> when <paramref name="allowSimple"/> is <c>true</c>.
        /// </summary>
        /// <param name="payload">The parsed request body.</param>
        /// <param name="getHeader">
        /// Returns the value of a request header, or <c>null</c> when it is absent. In ASP.NET Core:
        /// <c>name =&gt; request.Headers[name].FirstOrDefault()</c>.
        /// </param>
        /// <param name="secret">The webhook secret of the destination.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">The secret is null or empty.</exception>
        public static DiditEvent VerifyParsed(JsonElement payload, Func<string, string?> getHeader, string secret, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            RequireSecret(secret);
            var empty = default(WebhookHeaders);
            return VerifyCoreSingle(null, payload, in empty, NotNull(getHeader, nameof(getHeader)), secret, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>
        /// Verifies a webhook delivery from its already parsed JSON body against any of several secrets. Only
        /// <c>X-Signature-V2</c> (and <c>X-Signature-V2-Previous</c>) can be checked, plus <c>X-Signature-Simple</c> when
        /// <paramref name="allowSimple"/> is <c>true</c>.
        /// </summary>
        /// <param name="payload">The parsed request body.</param>
        /// <param name="getHeader">
        /// Returns the value of a request header, or <c>null</c> when it is absent. In ASP.NET Core:
        /// <c>name =&gt; request.Headers[name].FirstOrDefault()</c>.
        /// </param>
        /// <param name="secrets">The webhook secrets to accept, for example the new and the old one during a rotation.</param>
        /// <param name="tolerance">How far the delivery's timestamp may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <param name="allowSimple">Also accept the deprecated <c>X-Signature-Simple</c>, which does not cover the body.</param>
        /// <returns>The verified event.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, or one of them is null or empty.</exception>
        public static DiditEvent VerifyParsed(JsonElement payload, Func<string, string?> getHeader, IEnumerable<string> secrets, TimeSpan? tolerance = null, bool allowSimple = false)
        {
            var secretList = ToSecretList(secrets);
            var empty = default(WebhookHeaders);
            return VerifyCoreMultiple(null, payload, in empty, NotNull(getHeader, nameof(getHeader)), secretList, ToleranceOrDefault(tolerance), allowSimple, DateTimeOffset.UtcNow);
        }

        /// <summary>
        /// Returns the canonical JSON of a document: the string <c>X-Signature-V2</c> signs. Keys are sorted by code point,
        /// there is no whitespace, non-ASCII characters are written as is, and numbers follow Python's formatting.
        /// </summary>
        /// <param name="json">A JSON document.</param>
        /// <returns>The canonical JSON.</returns>
        /// <exception cref="JsonException"><paramref name="json"/> is not valid JSON.</exception>
        public static string Canonicalize(string json)
        {
            using var document = JsonDocument.Parse(NotNull(json, nameof(json)), WebhookCanonicalJson.DocumentOptions);
            return WebhookCanonicalJson.Canonicalize(document.RootElement);
        }

        /// <summary>
        /// Returns the canonical JSON of a parsed value: the string <c>X-Signature-V2</c> signs. Keys are sorted by code
        /// point, there is no whitespace, non-ASCII characters are written as is, and numbers follow Python's formatting.
        /// </summary>
        /// <param name="value">A parsed JSON value.</param>
        /// <returns>The canonical JSON.</returns>
        /// <exception cref="ArgumentException"><paramref name="value"/> is the default (undefined) element.</exception>
        /// <exception cref="JsonException">A string in <paramref name="value"/> is not valid Unicode.</exception>
        public static string Canonicalize(JsonElement value) => WebhookCanonicalJson.Canonicalize(value);

        /// <summary>The verification itself, with an explicit clock. Exactly one of <paramref name="rawBody"/> and <paramref name="parsed"/> is set.</summary>
        internal static DiditEvent VerifyCore(
            byte[]? rawBody,
            JsonElement? parsed,
            Func<string, string?> getHeader,
            IReadOnlyList<string> secrets,
            TimeSpan tolerance,
            bool allowSimple,
            DateTimeOffset now)
        {
            if (secrets is null || secrets.Count == 0)
            {
                throw new ConfigurationException("A webhook secret is required.");
            }

            if (secrets.Count == 1)
            {
                var secret = RequireSecret(secrets[0]);
                var empty = default(WebhookHeaders);
                return VerifyCoreSingle(rawBody, parsed, in empty, NotNull(getHeader, nameof(getHeader)), secret, tolerance, allowSimple, now);
            }

            var emptyHeaders = default(WebhookHeaders);
            return VerifyCoreMultiple(rawBody, parsed, in emptyHeaders, NotNull(getHeader, nameof(getHeader)), secrets, tolerance, allowSimple, now);
        }

        private static DiditEvent VerifyStringSingle(
            string rawBody,
            in WebhookHeaders extracted,
            Func<string, string?>? getHeader,
            string secret,
            TimeSpan tolerance,
            bool allowSimple,
            DateTimeOffset now)
        {
#if NET8_0_OR_GREATER
            var maxBytes = Encoding.UTF8.GetMaxByteCount(rawBody.Length);
            var rented = ArrayPool<byte>.Shared.Rent(maxBytes);
            try
            {
                var length = Encoding.UTF8.GetBytes(rawBody.AsSpan(), rented);
                return VerifyCoreSingleSpan(rented.AsSpan(0, length), hasRawBody: true, null, in extracted, getHeader, secret, tolerance, allowSimple, now);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(rented);
            }
#else
            return VerifyCoreSingle(Encoding.UTF8.GetBytes(rawBody), null, in extracted, getHeader, secret, tolerance, allowSimple, now);
#endif
        }

        private static DiditEvent VerifyCoreSingle(
            byte[]? rawBody,
            JsonElement? parsed,
            in WebhookHeaders extracted,
            Func<string, string?>? getHeader,
            string secret,
            TimeSpan tolerance,
            bool allowSimple,
            DateTimeOffset now)
        {
#if NET8_0_OR_GREATER
            return VerifyCoreSingleSpan(rawBody is null ? ReadOnlySpan<byte>.Empty : rawBody.AsSpan(), rawBody is not null, parsed, in extracted, getHeader, secret, tolerance, allowSimple, now);
#else
            if (tolerance < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(tolerance), "The tolerance must not be negative.");
            }

            var payload = rawBody is not null ? ParseBody(rawBody) : ParsedBody(parsed);
            var timestamp = VerifyTimestamp(payload, in extracted, getHeader, tolerance, now);

            var keys = new[] { Encoding.UTF8.GetBytes(secret) };
            var verifiedBy = MatchMultipleKeys(keys, rawBody, payload, timestamp, allowSimple, in extracted, getHeader, out var anyHeader);
            if (verifiedBy is null)
            {
                throw anyHeader
                    ? new WebhookVerificationException(WebhookVerificationReason.InvalidSignature, "No webhook signature matches the secret.")
                    : new WebhookVerificationException(WebhookVerificationReason.MissingSignature, "The webhook has no signature header.");
            }

            return WebhookEventFactory.Create(payload, verifiedBy.Value);
#endif
        }

#if NET8_0_OR_GREATER
        private static DiditEvent VerifyCoreSingleSpan(
            ReadOnlySpan<byte> rawBody,
            bool hasRawBody,
            JsonElement? parsed,
            in WebhookHeaders extracted,
            Func<string, string?>? getHeader,
            string secret,
            TimeSpan tolerance,
            bool allowSimple,
            DateTimeOffset now)
        {
            if (tolerance < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(tolerance), "The tolerance must not be negative.");
            }

            var payload = hasRawBody ? ParseBody(rawBody) : ParsedBody(parsed);
            var timestamp = VerifyTimestamp(payload, in extracted, getHeader, tolerance, now);

            Span<byte> stackKey = stackalloc byte[256];
            ReadOnlySpan<byte> key = secret.Length <= 85
                ? stackKey.Slice(0, Encoding.UTF8.GetBytes(secret.AsSpan(), stackKey))
                : Encoding.UTF8.GetBytes(secret);

            var verifiedBy = MatchSingleKey(key, rawBody, hasRawBody, payload, timestamp, allowSimple, in extracted, getHeader, out var anyHeader);
            if (verifiedBy is null)
            {
                throw anyHeader
                    ? new WebhookVerificationException(WebhookVerificationReason.InvalidSignature, "No webhook signature matches the secret.")
                    : new WebhookVerificationException(WebhookVerificationReason.MissingSignature, "The webhook has no signature header.");
            }

            return WebhookEventFactory.Create(payload, verifiedBy.Value);
        }
#endif

        private static DiditEvent VerifyCoreMultiple(
            byte[]? rawBody,
            JsonElement? parsed,
            in WebhookHeaders extracted,
            Func<string, string?>? getHeader,
            IReadOnlyList<string> secrets,
            TimeSpan tolerance,
            bool allowSimple,
            DateTimeOffset now)
        {
            var keys = SecretKeys(secrets);
            if (tolerance < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(tolerance), "The tolerance must not be negative.");
            }

            var payload = rawBody is not null ? ParseBody(rawBody) : ParsedBody(parsed);
            var timestamp = VerifyTimestamp(payload, in extracted, getHeader, tolerance, now);

            var verifiedBy = MatchMultipleKeys(keys, rawBody, payload, timestamp, allowSimple, in extracted, getHeader, out var anyHeader);
            if (verifiedBy is null)
            {
                throw anyHeader
                    ? new WebhookVerificationException(WebhookVerificationReason.InvalidSignature, "No webhook signature matches the secret.")
                    : new WebhookVerificationException(WebhookVerificationReason.MissingSignature, "The webhook has no signature header.");
            }

            return WebhookEventFactory.Create(payload, verifiedBy.Value);
        }

        private static long VerifyTimestamp(
            JsonElement payload,
            in WebhookHeaders extracted,
            Func<string, string?>? getHeader,
            TimeSpan tolerance,
            DateTimeOffset now)
        {
            // 1. The body's timestamp, cross-checked with X-Timestamp.
            if (!payload.TryGetProperty("timestamp", out var timestampElement)
                || timestampElement.ValueKind != JsonValueKind.Number
                || !timestampElement.TryGetInt64(out var timestamp))
            {
                throw new WebhookVerificationException(WebhookVerificationReason.MissingTimestamp, "The webhook body has no integer timestamp.");
            }

            var timestampHeader = getHeader is null ? extracted.Timestamp : ReadHeader(getHeader, TimestampHeader, "x-timestamp");
            if (timestampHeader is not null
                && !(long.TryParse(timestampHeader, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var headerTimestamp) && headerTimestamp == timestamp))
            {
                throw new WebhookVerificationException(WebhookVerificationReason.TimestampMismatch, "The X-Timestamp header does not match the body's timestamp.");
            }

            // 2. Freshness.
            var nowSeconds = (now.UtcTicks - UnixEpochTicks) / (decimal)TimeSpan.TicksPerSecond;
            var toleranceSeconds = tolerance.Ticks / (decimal)TimeSpan.TicksPerSecond;
            if (Math.Abs(nowSeconds - timestamp) > toleranceSeconds)
            {
                throw new WebhookVerificationException(
                    WebhookVerificationReason.TimestampOutOfTolerance,
                    "The webhook timestamp is outside the tolerance of " + toleranceSeconds.ToString(CultureInfo.InvariantCulture) + " seconds.");
            }

            return timestamp;
        }

        /// <summary>The <c>X-Signature-Simple</c> message: <c>"{timestamp}:{session_id}:{status}:{webhook_type}"</c>.</summary>
        internal static string SimpleMessage(JsonElement payload, long timestamp) =>
            string.Concat(
                timestamp.ToString(CultureInfo.InvariantCulture),
                ":",
                SimpleField(payload, "session_id"),
                ":",
                SimpleField(payload, "status"),
                ":",
                SimpleField(payload, "webhook_type"));

#if NET8_0_OR_GREATER
        private static WebhookSignature? MatchSingleKey(
            ReadOnlySpan<byte> key,
            ReadOnlySpan<byte> rawBody,
            bool hasRawBody,
            JsonElement payload,
            long timestamp,
            bool allowSimple,
            in WebhookHeaders extracted,
            Func<string, string?>? getHeader,
            out bool anyHeader)
        {
            anyHeader = false;
            Span<byte> computed = stackalloc byte[WebhookCrypto.SignatureLength];
            Span<byte> sigBuf = stackalloc byte[WebhookCrypto.SignatureLength];
            Span<byte> prevBuf = stackalloc byte[WebhookCrypto.SignatureLength];

            // Fast path: raw body X-Signature / X-Signature-Previous.
            var signature = getHeader is null ? extracted.Signature : ReadHeader(getHeader, SignatureHeader, "x-signature");
            if (signature is not null)
            {
                anyHeader = true;
                if (hasRawBody && WebhookCrypto.TryParseSignature(signature.AsSpan(), sigBuf))
                {
                    WebhookCrypto.ComputeHmacSha256(key, rawBody, computed);
                    if (WebhookCrypto.Matches(computed, sigBuf))
                    {
                        return WebhookSignature.RawBody;
                    }

                    // Raw HMAC is already computed; check X-Signature-Previous against it before moving to V2.
                    var signaturePrev = getHeader is null ? extracted.SignaturePrevious : ReadHeader(getHeader, SignaturePreviousHeader, "x-signature-previous");
                    if (signaturePrev is not null)
                    {
                        if (WebhookCrypto.TryParseSignature(signaturePrev.AsSpan(), prevBuf) && WebhookCrypto.Matches(computed, prevBuf))
                        {
                            return WebhookSignature.RawBody;
                        }
                    }

                    goto CheckV2;
                }
            }

            var signaturePrevious = getHeader is null ? extracted.SignaturePrevious : ReadHeader(getHeader, SignaturePreviousHeader, "x-signature-previous");
            if (signaturePrevious is not null)
            {
                anyHeader = true;
                if (hasRawBody && WebhookCrypto.TryParseSignature(signaturePrevious.AsSpan(), prevBuf))
                {
                    WebhookCrypto.ComputeHmacSha256(key, rawBody, computed);
                    if (WebhookCrypto.Matches(computed, prevBuf))
                    {
                        return WebhookSignature.RawBody;
                    }
                }
            }

        CheckV2:
            var signatureV2 = getHeader is null ? extracted.SignatureV2 : ReadHeader(getHeader, SignatureV2Header, "x-signature-v2");
            var signatureV2Previous = getHeader is null ? extracted.SignatureV2Previous : ReadHeader(getHeader, SignatureV2PreviousHeader, "x-signature-v2-previous");
            if (signatureV2 is not null || signatureV2Previous is not null)
            {
                anyHeader = true;
                var hasV2 = signatureV2 is not null && WebhookCrypto.TryParseSignature(signatureV2.AsSpan(), sigBuf);
                var hasV2Prev = signatureV2Previous is not null && WebhookCrypto.TryParseSignature(signatureV2Previous.AsSpan(), prevBuf);
                if (hasV2 || hasV2Prev)
                {
                    var canonical = TryCanonicalString(payload);
                    if (canonical is not null)
                    {
                        var rented = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetMaxByteCount(canonical.Length));
                        try
                        {
                            var length = Encoding.UTF8.GetBytes(canonical.AsSpan(), rented);
                            WebhookCrypto.ComputeHmacSha256(key, rented.AsSpan(0, length), computed);
                        }
                        finally
                        {
                            ArrayPool<byte>.Shared.Return(rented);
                        }

                        if ((hasV2 && WebhookCrypto.Matches(computed, sigBuf)) || (hasV2Prev && WebhookCrypto.Matches(computed, prevBuf)))
                        {
                            return WebhookSignature.Canonical;
                        }
                    }
                }
            }

            var signatureSimple = getHeader is null ? extracted.SignatureSimple : ReadHeader(getHeader, SignatureSimpleHeader, "x-signature-simple");
            var signatureSimplePrevious = getHeader is null ? extracted.SignatureSimplePrevious : ReadHeader(getHeader, SignatureSimplePreviousHeader, "x-signature-simple-previous");
            if (signatureSimple is not null || signatureSimplePrevious is not null)
            {
                anyHeader = true;
                if (allowSimple)
                {
                    var hasSimple = signatureSimple is not null && WebhookCrypto.TryParseSignature(signatureSimple.AsSpan(), sigBuf);
                    var hasSimplePrev = signatureSimplePrevious is not null && WebhookCrypto.TryParseSignature(signatureSimplePrevious.AsSpan(), prevBuf);
                    if (hasSimple || hasSimplePrev)
                    {
                        var simpleText = SimpleMessage(payload, timestamp);
                        var rented = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetMaxByteCount(simpleText.Length));
                        try
                        {
                            var length = Encoding.UTF8.GetBytes(simpleText.AsSpan(), rented);
                            WebhookCrypto.ComputeHmacSha256(key, rented.AsSpan(0, length), computed);
                        }
                        finally
                        {
                            ArrayPool<byte>.Shared.Return(rented);
                        }

                        if ((hasSimple && WebhookCrypto.Matches(computed, sigBuf)) || (hasSimplePrev && WebhookCrypto.Matches(computed, prevBuf)))
                        {
                            return WebhookSignature.Simple;
                        }
                    }
                }
            }

            return null;
        }
#endif

        private static WebhookSignature? MatchMultipleKeys(
            byte[][] keys,
            byte[]? rawBody,
            JsonElement payload,
            long timestamp,
            bool allowSimple,
            in WebhookHeaders extracted,
            Func<string, string?>? getHeader,
            out bool anyHeader)
        {
            anyHeader = false;
            var signature = getHeader is null ? extracted.Signature : ReadHeader(getHeader, SignatureHeader, "x-signature");
            var signaturePrevious = getHeader is null ? extracted.SignaturePrevious : ReadHeader(getHeader, SignaturePreviousHeader, "x-signature-previous");
            if (signature is not null || signaturePrevious is not null)
            {
                anyHeader = true;
                if (rawBody is not null)
                {
                    var parsedSig = WebhookCrypto.ParseSignature(signature);
                    var parsedPrev = WebhookCrypto.ParseSignature(signaturePrevious);
                    if ((parsedSig is not null || parsedPrev is not null) && AnyMatches(keys, rawBody, parsedSig, parsedPrev))
                    {
                        return WebhookSignature.RawBody;
                    }
                }
            }

            var signatureV2 = getHeader is null ? extracted.SignatureV2 : ReadHeader(getHeader, SignatureV2Header, "x-signature-v2");
            var signatureV2Previous = getHeader is null ? extracted.SignatureV2Previous : ReadHeader(getHeader, SignatureV2PreviousHeader, "x-signature-v2-previous");
            if (signatureV2 is not null || signatureV2Previous is not null)
            {
                anyHeader = true;
                var parsedV2 = WebhookCrypto.ParseSignature(signatureV2);
                var parsedV2Prev = WebhookCrypto.ParseSignature(signatureV2Previous);
                if (parsedV2 is not null || parsedV2Prev is not null)
                {
                    var canonical = TryCanonicalBytes(payload);
                    if (canonical is not null && AnyMatches(keys, canonical, parsedV2, parsedV2Prev))
                    {
                        return WebhookSignature.Canonical;
                    }
                }
            }

            var signatureSimple = getHeader is null ? extracted.SignatureSimple : ReadHeader(getHeader, SignatureSimpleHeader, "x-signature-simple");
            var signatureSimplePrevious = getHeader is null ? extracted.SignatureSimplePrevious : ReadHeader(getHeader, SignatureSimplePreviousHeader, "x-signature-simple-previous");
            if (signatureSimple is not null || signatureSimplePrevious is not null)
            {
                anyHeader = true;
                if (allowSimple)
                {
                    var parsedSimple = WebhookCrypto.ParseSignature(signatureSimple);
                    var parsedSimplePrev = WebhookCrypto.ParseSignature(signatureSimplePrevious);
                    if ((parsedSimple is not null || parsedSimplePrev is not null)
                        && AnyMatches(keys, Encoding.UTF8.GetBytes(SimpleMessage(payload, timestamp)), parsedSimple, parsedSimplePrev))
                    {
                        return WebhookSignature.Simple;
                    }
                }
            }

            return null;
        }

        private static bool AnyMatches(byte[][] keys, byte[] message, byte[]? current, byte[]? previous)
        {
#if NET8_0_OR_GREATER
            Span<byte> computed = stackalloc byte[WebhookCrypto.SignatureLength];
            foreach (var key in keys)
            {
                WebhookCrypto.ComputeHmacSha256(key, message, computed);
                if ((current is not null && WebhookCrypto.Matches(computed, current))
                    || (previous is not null && WebhookCrypto.Matches(computed, previous)))
                {
                    return true;
                }
            }
#else
            foreach (var key in keys)
            {
                var computed = WebhookCrypto.HmacSha256(key, message);
                if (WebhookCrypto.Matches(computed, current) || WebhookCrypto.Matches(computed, previous))
                {
                    return true;
                }
            }
#endif

            return false;
        }

#if NET8_0_OR_GREATER
        private static string? TryCanonicalString(JsonElement payload)
        {
            try
            {
                return WebhookCanonicalJson.Canonicalize(payload);
            }
            catch (JsonException)
            {
                // Not representable (a lone surrogate); the backend cannot have signed it either.
                return null;
            }
        }
#endif

        private static byte[]? TryCanonicalBytes(JsonElement payload)
        {
            try
            {
                return Encoding.UTF8.GetBytes(WebhookCanonicalJson.Canonicalize(payload));
            }
            catch (JsonException)
            {
                // Not representable (a lone surrogate); the backend cannot have signed it either.
                return null;
            }
        }

        // The backend's str(data.get(name, "")): a missing field is empty, JSON null is "None", booleans are "True"/"False".
        private static string SimpleField(JsonElement payload, string name)
        {
            if (!payload.TryGetProperty(name, out var value))
            {
                return string.Empty;
            }

            return value.ValueKind switch
            {
                JsonValueKind.String => WebhookJson.ReadString(value) ?? string.Empty,
                JsonValueKind.Number => value.GetRawText(),
                JsonValueKind.True => "True",
                JsonValueKind.False => "False",
                JsonValueKind.Null => "None",
                _ => string.Empty,
            };
        }

        private static byte[][] SecretKeys(IReadOnlyList<string>? secrets)
        {
            if (secrets is null || secrets.Count == 0)
            {
                throw new ConfigurationException("A webhook secret is required.");
            }

            var keys = new byte[secrets.Count][];
            for (var i = 0; i < secrets.Count; i++)
            {
                keys[i] = Encoding.UTF8.GetBytes(RequireSecret(secrets[i]));
            }

            return keys;
        }

        // Validates the secrets first, so a configuration error wins over any other failure.
        private static List<string> ToSecretList(IEnumerable<string>? secrets)
        {
            var list = secrets is null ? new List<string>() : new List<string>(secrets);
            if (list.Count == 0)
            {
                throw new ConfigurationException("A webhook secret is required.");
            }

            foreach (var secret in list)
            {
                RequireSecret(secret);
            }

            return list;
        }

        private static string RequireSecret(string secret) =>
            string.IsNullOrEmpty(secret) ? throw new ConfigurationException("The webhook secret must not be empty.") : secret;

        private static TimeSpan ToleranceOrDefault(TimeSpan? tolerance) => tolerance ?? DefaultTolerance;

        private static JsonElement ParseBody(byte[] rawBody)
        {
            ReadOnlySpan<byte> span = rawBody;
            if (span.Length >= 3 && span[0] == 0xEF && span[1] == 0xBB && span[2] == 0xBF)
            {
                span = span.Slice(3);
            }

            try
            {
                var reader = new Utf8JsonReader(span, WebhookCanonicalJson.ReaderOptions);
                if (!reader.Read() || !JsonElement.TryParseValue(ref reader, out var element))
                {
                    throw new WebhookVerificationException(WebhookVerificationReason.InvalidPayload, "The webhook body is not valid JSON.");
                }

                if (reader.Read())
                {
                    throw new WebhookVerificationException(WebhookVerificationReason.InvalidPayload, "The webhook body is not valid JSON.");
                }

                var root = element!.Value;
                if (root.ValueKind != JsonValueKind.Object)
                {
                    throw new WebhookVerificationException(WebhookVerificationReason.InvalidPayload, "The webhook body is not a JSON object.");
                }

                return root;
            }
            catch (JsonException)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.InvalidPayload, "The webhook body is not valid JSON.");
            }
        }

        private static JsonElement ParsedBody(JsonElement? parsed)
        {
            if (parsed is not { } value)
            {
                throw new ArgumentNullException(nameof(parsed));
            }

            if (value.ValueKind != JsonValueKind.Object)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.InvalidPayload, "The webhook body is not a JSON object.");
            }

            return value.Clone();
        }

        // Absent, empty and blank values all read as absent. Adapters that look headers up case-sensitively still
        // find the lowercase spelling.
        private static string? ReadHeader(Func<string, string?> getHeader, string name, string lowercaseName)
        {
            var value = getHeader(name);
            if (string.IsNullOrWhiteSpace(value))
            {
                value = getHeader(lowercaseName);
            }

            return string.IsNullOrWhiteSpace(value) ? null : value!.Trim();
        }

        private static WebhookHeaders ExtractHeaders(IEnumerable<KeyValuePair<string, string>> headers)
        {
            NotNull(headers, nameof(headers));
            var result = default(WebhookHeaders);
            foreach (var header in headers)
            {
                // The first non-empty value of a repeated header wins.
                var key = header.Key;
                if (key is null || string.IsNullOrWhiteSpace(header.Value))
                {
                    continue;
                }

                switch (key.Length)
                {
                    case 11 when result.Timestamp is null && string.Equals(key, TimestampHeader, StringComparison.OrdinalIgnoreCase):
                        result.Timestamp = header.Value.Trim();
                        break;
                    case 11 when result.Signature is null && string.Equals(key, SignatureHeader, StringComparison.OrdinalIgnoreCase):
                        result.Signature = header.Value.Trim();
                        break;
                    case 14 when result.SignatureV2 is null && string.Equals(key, SignatureV2Header, StringComparison.OrdinalIgnoreCase):
                        result.SignatureV2 = header.Value.Trim();
                        break;
                    case 18 when result.SignatureSimple is null && string.Equals(key, SignatureSimpleHeader, StringComparison.OrdinalIgnoreCase):
                        result.SignatureSimple = header.Value.Trim();
                        break;
                    case 20 when result.SignaturePrevious is null && string.Equals(key, SignaturePreviousHeader, StringComparison.OrdinalIgnoreCase):
                        result.SignaturePrevious = header.Value.Trim();
                        break;
                    case 23 when result.SignatureV2Previous is null && string.Equals(key, SignatureV2PreviousHeader, StringComparison.OrdinalIgnoreCase):
                        result.SignatureV2Previous = header.Value.Trim();
                        break;
                    case 27 when result.SignatureSimplePrevious is null && string.Equals(key, SignatureSimplePreviousHeader, StringComparison.OrdinalIgnoreCase):
                        result.SignatureSimplePrevious = header.Value.Trim();
                        break;
                }
            }

            return result;
        }

        private struct WebhookHeaders
        {
            public string? Timestamp;
            public string? Signature;
            public string? SignaturePrevious;
            public string? SignatureV2;
            public string? SignatureV2Previous;
            public string? SignatureSimple;
            public string? SignatureSimplePrevious;
        }

        private static byte[] Utf8(string value, string parameterName) => Encoding.UTF8.GetBytes(NotNull(value, parameterName));

        private static T NotNull<T>(T value, string parameterName)
            where T : class =>
            value ?? throw new ArgumentNullException(parameterName);
    }
}
