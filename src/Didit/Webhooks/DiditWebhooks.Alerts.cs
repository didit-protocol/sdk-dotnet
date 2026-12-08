using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using Didit.Internal;

namespace Didit
{
    public static partial class DiditWebhooks
    {
        /// <summary>Verifies an alert webhook delivery and returns its typed alert.</summary>
        /// <param name="rawBody">The request body bytes exactly as received.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secret">The full signing secret of the Alert webhook destination, including <c>whsec_</c>.</param>
        /// <param name="tolerance">How far <c>X-Timestamp</c> may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <returns>The verified alert.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">The secret is null or empty, or the tolerance is negative.</exception>
        public static DiditAlert VerifyAlert(byte[] rawBody, IEnumerable<KeyValuePair<string, string>> headers, string secret, TimeSpan? tolerance = null) =>
            VerifyAlert(rawBody, headers, new[] { secret }, tolerance);

        /// <summary>Verifies an alert webhook delivery against any of several secrets and returns its typed alert.</summary>
        /// <param name="rawBody">The request body bytes exactly as received.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secrets">The signing secrets to accept, each in full including <c>whsec_</c>.</param>
        /// <param name="tolerance">How far <c>X-Timestamp</c> may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <returns>The verified alert.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, one of them is null or empty, or the tolerance is negative.</exception>
        public static DiditAlert VerifyAlert(byte[] rawBody, IEnumerable<KeyValuePair<string, string>> headers, IEnumerable<string> secrets, TimeSpan? tolerance = null)
        {
            var secretList = ToSecretList(secrets);
            return VerifyAlertCore(rawBody, null, AlertHeaderLookup(headers), secretList, ToleranceOrDefault(tolerance), DateTimeOffset.UtcNow);
        }

        /// <summary>Verifies an alert webhook delivery and returns its typed alert.</summary>
        /// <param name="rawBody">The request body bytes exactly as received.</param>
        /// <param name="getHeader">
        /// Returns the value of a request header, or <c>null</c> when it is absent. In ASP.NET Core:
        /// <c>name =&gt; request.Headers[name].FirstOrDefault()</c>.
        /// </param>
        /// <param name="secret">The full signing secret of the Alert webhook destination, including <c>whsec_</c>.</param>
        /// <param name="tolerance">How far <c>X-Timestamp</c> may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <returns>The verified alert.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">The secret is null or empty, or the tolerance is negative.</exception>
        public static DiditAlert VerifyAlert(byte[] rawBody, Func<string, string?> getHeader, string secret, TimeSpan? tolerance = null) =>
            VerifyAlert(rawBody, getHeader, new[] { secret }, tolerance);

        /// <summary>Verifies an alert webhook delivery against any of several secrets and returns its typed alert.</summary>
        /// <param name="rawBody">The request body bytes exactly as received.</param>
        /// <param name="getHeader">
        /// Returns the value of a request header, or <c>null</c> when it is absent. In ASP.NET Core:
        /// <c>name =&gt; request.Headers[name].FirstOrDefault()</c>.
        /// </param>
        /// <param name="secrets">The signing secrets to accept, each in full including <c>whsec_</c>.</param>
        /// <param name="tolerance">How far <c>X-Timestamp</c> may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <returns>The verified alert.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, one of them is null or empty, or the tolerance is negative.</exception>
        public static DiditAlert VerifyAlert(byte[] rawBody, Func<string, string?> getHeader, IEnumerable<string> secrets, TimeSpan? tolerance = null)
        {
            var secretList = ToSecretList(secrets);
            return VerifyAlertCore(rawBody, null, getHeader, secretList, ToleranceOrDefault(tolerance), DateTimeOffset.UtcNow);
        }

        /// <summary>
        /// Verifies an alert webhook delivery and returns its typed alert. The body is encoded back to UTF-8, which gives
        /// the bytes Didit sent only when nothing re-encoded them: prefer the <c>byte[]</c> overload.
        /// </summary>
        /// <param name="rawBody">The request body exactly as received, decoded as UTF-8.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secret">The full signing secret of the Alert webhook destination, including <c>whsec_</c>.</param>
        /// <param name="tolerance">How far <c>X-Timestamp</c> may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <returns>The verified alert.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">The secret is null or empty, or the tolerance is negative.</exception>
        public static DiditAlert VerifyAlert(string rawBody, IEnumerable<KeyValuePair<string, string>> headers, string secret, TimeSpan? tolerance = null) =>
            VerifyAlert(rawBody, headers, new[] { secret }, tolerance);

        /// <summary>
        /// Verifies an alert webhook delivery against any of several secrets and returns its typed alert. Prefer the
        /// <c>byte[]</c> overload.
        /// </summary>
        /// <param name="rawBody">The request body exactly as received, decoded as UTF-8.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secrets">The signing secrets to accept, each in full including <c>whsec_</c>.</param>
        /// <param name="tolerance">How far <c>X-Timestamp</c> may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <returns>The verified alert.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, one of them is null or empty, or the tolerance is negative.</exception>
        public static DiditAlert VerifyAlert(string rawBody, IEnumerable<KeyValuePair<string, string>> headers, IEnumerable<string> secrets, TimeSpan? tolerance = null)
        {
            var secretList = ToSecretList(secrets);
            return VerifyAlertCore(null, rawBody, AlertHeaderLookup(headers), secretList, ToleranceOrDefault(tolerance), DateTimeOffset.UtcNow);
        }

        /// <summary>
        /// Verifies an alert webhook delivery and returns its typed alert. The body is encoded back to UTF-8, which gives
        /// the bytes Didit sent only when nothing re-encoded them: prefer the <c>byte[]</c> overload.
        /// </summary>
        /// <param name="rawBody">The request body exactly as received, decoded as UTF-8.</param>
        /// <param name="getHeader">
        /// Returns the value of a request header, or <c>null</c> when it is absent. In ASP.NET Core:
        /// <c>name =&gt; request.Headers[name].FirstOrDefault()</c>.
        /// </param>
        /// <param name="secret">The full signing secret of the Alert webhook destination, including <c>whsec_</c>.</param>
        /// <param name="tolerance">How far <c>X-Timestamp</c> may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <returns>The verified alert.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">The secret is null or empty, or the tolerance is negative.</exception>
        public static DiditAlert VerifyAlert(string rawBody, Func<string, string?> getHeader, string secret, TimeSpan? tolerance = null) =>
            VerifyAlert(rawBody, getHeader, new[] { secret }, tolerance);

        /// <summary>
        /// Verifies an alert webhook delivery against any of several secrets and returns its typed alert. Prefer the
        /// <c>byte[]</c> overload.
        /// </summary>
        /// <param name="rawBody">The request body exactly as received, decoded as UTF-8.</param>
        /// <param name="getHeader">
        /// Returns the value of a request header, or <c>null</c> when it is absent. In ASP.NET Core:
        /// <c>name =&gt; request.Headers[name].FirstOrDefault()</c>.
        /// </param>
        /// <param name="secrets">The signing secrets to accept, each in full including <c>whsec_</c>.</param>
        /// <param name="tolerance">How far <c>X-Timestamp</c> may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <returns>The verified alert.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, one of them is null or empty, or the tolerance is negative.</exception>
        public static DiditAlert VerifyAlert(string rawBody, Func<string, string?> getHeader, IEnumerable<string> secrets, TimeSpan? tolerance = null)
        {
            var secretList = ToSecretList(secrets);
            return VerifyAlertCore(null, rawBody, getHeader, secretList, ToleranceOrDefault(tolerance), DateTimeOffset.UtcNow);
        }

        /// <summary>The alert verification itself, with an explicit clock. Nothing is parsed before the signature matches.</summary>
        internal static DiditAlert VerifyAlertCore(
            byte[] rawBody,
            Func<string, string?> getHeader,
            IReadOnlyList<string> secrets,
            TimeSpan tolerance,
            DateTimeOffset now)
        {
            return VerifyAlertCore(rawBody, null, getHeader, secrets, tolerance, now);
        }

        /// <summary>
        /// The alert verification, given the body as bytes or as text. The body is used only once both headers are well
        /// formed and the timestamp is fresh: a malformed header is rejected before the body is encoded, copied or hashed.
        /// </summary>
        private static DiditAlert VerifyAlertCore(
            byte[]? rawBody,
            string? rawText,
            Func<string, string?> getHeader,
            IReadOnlyList<string> secrets,
            TimeSpan tolerance,
            DateTimeOffset now)
        {
            var keys = SecretKeys(secrets);
            if (tolerance < TimeSpan.Zero)
            {
                throw new ConfigurationException("The webhook tolerance must not be negative.");
            }

            if (rawBody is null && rawText is null)
            {
                throw new ArgumentNullException(nameof(rawBody));
            }

            NotNull(getHeader, nameof(getHeader));

            // 1. X-Timestamp exactly as received: unix seconds, ASCII digits only, nothing trimmed. The body carries no timestamp.
            var timestampHeader = ReadAlertHeader(getHeader, TimestampHeader, "x-timestamp");
            if (timestampHeader is null
                || !IsDigits(timestampHeader)
                || !long.TryParse(timestampHeader, NumberStyles.None, CultureInfo.InvariantCulture, out var timestamp))
            {
                throw new WebhookVerificationException(WebhookVerificationReason.MissingTimestamp, "The alert has no integer X-Timestamp header.");
            }

            // 2. Freshness, before the signature and before parsing.
            var nowSeconds = (now.UtcTicks - UnixEpochTicks) / (decimal)TimeSpan.TicksPerSecond;
            var toleranceSeconds = tolerance.Ticks / (decimal)TimeSpan.TicksPerSecond;
            if (Math.Abs(nowSeconds - timestamp) > toleranceSeconds)
            {
                throw new WebhookVerificationException(
                    WebhookVerificationReason.TimestampOutOfTolerance,
                    "The alert timestamp is outside the tolerance of " + toleranceSeconds.ToString(CultureInfo.InvariantCulture) + " seconds.");
            }

            // 3. X-Signature-V2 exactly as received: 64 lowercase hex characters, or it never matches.
            var signatureHeader = ReadAlertHeader(getHeader, SignatureV2Header, "x-signature-v2");
            if (signatureHeader is null)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.MissingSignature, "The alert has no X-Signature-V2 header.");
            }

            var signature = IsLowercaseHexDigest(signatureHeader) ? WebhookCrypto.ParseSignature(signatureHeader) : null;
            if (signature is null)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.InvalidSignature, "The alert signature is not 64 lowercase hex characters.");
            }

            // 4. The HMAC of "<X-Timestamp>.<raw body>", compared in constant time against every secret.
            var body = rawBody ?? Encoding.UTF8.GetBytes(rawText!);
            var prefix = Encoding.ASCII.GetBytes(timestampHeader + ".");
            var message = new byte[prefix.Length + body.Length];
            Buffer.BlockCopy(prefix, 0, message, 0, prefix.Length);
            Buffer.BlockCopy(body, 0, message, prefix.Length, body.Length);
            var matched = false;
            foreach (var key in keys)
            {
                matched |= WebhookCrypto.Matches(WebhookCrypto.HmacSha256(key, message), signature);
            }

            if (!matched)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.InvalidSignature, "The alert signature does not match the secret.");
            }

            // 5. Only now parse the authenticated body. It must be an object with a string webhook_type.
            try
            {
                _ = new UTF8Encoding(false, true).GetString(body);
            }
            catch (ArgumentException)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.InvalidPayload, "The alert body is not valid UTF-8.");
            }

            var payload = ParseBody(body);
            if (!payload.TryGetProperty("webhook_type", out var webhookType) || webhookType.ValueKind != JsonValueKind.String)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.InvalidPayload, "The alert body has no string webhook_type.");
            }

            return AlertFactory.Create(payload);
        }

        // A header value exactly as received; only an absent or empty value counts as missing.
        private static string? ReadAlertHeader(Func<string, string?> getHeader, string name, string lowercaseName)
        {
            var value = getHeader(name);
            if (string.IsNullOrEmpty(value))
            {
                value = getHeader(lowercaseName);
            }

            return string.IsNullOrEmpty(value) ? null : value;
        }

        // Like HeaderLookup, but keeps values exactly as received, whitespace included.
        private static Func<string, string?> AlertHeaderLookup(IEnumerable<KeyValuePair<string, string>> headers)
        {
            NotNull(headers, nameof(headers));
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var header in headers)
            {
                // The first non-empty value of a repeated header wins.
                if (header.Key is not null && !string.IsNullOrEmpty(header.Value) && !values.ContainsKey(header.Key))
                {
                    values[header.Key] = header.Value;
                }
            }

            return name => values.TryGetValue(name, out var value) ? value : null;
        }

        private static bool IsLowercaseHexDigest(string value)
        {
            if (value.Length != 64)
            {
                return false;
            }

            foreach (var c in value)
            {
                if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f')))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsDigits(string value)
        {
            foreach (var c in value)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }

            return value.Length > 0;
        }
    }
}
