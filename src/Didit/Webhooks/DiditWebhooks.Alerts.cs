using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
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
        /// <exception cref="ConfigurationException">The secret is null or empty.</exception>
        public static DiditAlert VerifyAlert(byte[] rawBody, IEnumerable<KeyValuePair<string, string>> headers, string secret, TimeSpan? tolerance = null) =>
            VerifyAlert(rawBody, headers, new[] { secret }, tolerance);

        /// <summary>Verifies an alert webhook delivery against any of several secrets and returns its typed alert.</summary>
        /// <param name="rawBody">The request body bytes exactly as received.</param>
        /// <param name="headers">The request headers. Names are matched case-insensitively.</param>
        /// <param name="secrets">The signing secrets to accept, each in full including <c>whsec_</c>.</param>
        /// <param name="tolerance">How far <c>X-Timestamp</c> may be from now. Defaults to <see cref="DefaultTolerance"/>.</param>
        /// <returns>The verified alert.</returns>
        /// <exception cref="WebhookVerificationException">The delivery failed verification; see <see cref="WebhookVerificationException.Reason"/>.</exception>
        /// <exception cref="ConfigurationException">No secret is given, or one of them is null or empty.</exception>
        public static DiditAlert VerifyAlert(byte[] rawBody, IEnumerable<KeyValuePair<string, string>> headers, IEnumerable<string> secrets, TimeSpan? tolerance = null)
        {
            var secretList = ToSecretList(secrets);
            return VerifyAlertCore(NotNull(rawBody, nameof(rawBody)), HeaderLookup(headers), secretList, ToleranceOrDefault(tolerance), DateTimeOffset.UtcNow);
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
        /// <exception cref="ConfigurationException">The secret is null or empty.</exception>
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
        /// <exception cref="ConfigurationException">No secret is given, or one of them is null or empty.</exception>
        public static DiditAlert VerifyAlert(byte[] rawBody, Func<string, string?> getHeader, IEnumerable<string> secrets, TimeSpan? tolerance = null)
        {
            var secretList = ToSecretList(secrets);
            return VerifyAlertCore(NotNull(rawBody, nameof(rawBody)), getHeader, secretList, ToleranceOrDefault(tolerance), DateTimeOffset.UtcNow);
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
        /// <exception cref="ConfigurationException">The secret is null or empty.</exception>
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
        /// <exception cref="ConfigurationException">No secret is given, or one of them is null or empty.</exception>
        public static DiditAlert VerifyAlert(string rawBody, IEnumerable<KeyValuePair<string, string>> headers, IEnumerable<string> secrets, TimeSpan? tolerance = null)
        {
            var secretList = ToSecretList(secrets);
            return VerifyAlertCore(Utf8(rawBody, nameof(rawBody)), HeaderLookup(headers), secretList, ToleranceOrDefault(tolerance), DateTimeOffset.UtcNow);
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
        /// <exception cref="ConfigurationException">The secret is null or empty.</exception>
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
        /// <exception cref="ConfigurationException">No secret is given, or one of them is null or empty.</exception>
        public static DiditAlert VerifyAlert(string rawBody, Func<string, string?> getHeader, IEnumerable<string> secrets, TimeSpan? tolerance = null)
        {
            var secretList = ToSecretList(secrets);
            return VerifyAlertCore(Utf8(rawBody, nameof(rawBody)), getHeader, secretList, ToleranceOrDefault(tolerance), DateTimeOffset.UtcNow);
        }

        /// <summary>The alert verification itself, with an explicit clock. Nothing is parsed before the signature matches.</summary>
        internal static DiditAlert VerifyAlertCore(
            byte[] rawBody,
            Func<string, string?> getHeader,
            IReadOnlyList<string> secrets,
            TimeSpan tolerance,
            DateTimeOffset now)
        {
            var keys = SecretKeys(secrets);
            NotNull(rawBody, nameof(rawBody));
            NotNull(getHeader, nameof(getHeader));
            if (tolerance < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(tolerance), "The tolerance must not be negative.");
            }

            // 1. X-Timestamp: unix seconds, digits only. The body carries no timestamp.
            var timestampHeader = ReadHeader(getHeader, TimestampHeader, "x-timestamp");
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

            // 3. X-Signature-V2 over "<X-Timestamp>.<raw body>". A malformed value counts as present but never matches.
            var signatureHeader = ReadHeader(getHeader, SignatureV2Header, "x-signature-v2");
            if (signatureHeader is null)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.MissingSignature, "The alert has no X-Signature-V2 header.");
            }

            var signature = WebhookCrypto.ParseSignature(signatureHeader);
            var prefix = Encoding.ASCII.GetBytes(timestampHeader + ".");
            var message = new byte[prefix.Length + rawBody.Length];
            Buffer.BlockCopy(prefix, 0, message, 0, prefix.Length);
            Buffer.BlockCopy(rawBody, 0, message, prefix.Length, rawBody.Length);
            var matched = false;
            foreach (var key in keys)
            {
                matched |= WebhookCrypto.Matches(WebhookCrypto.HmacSha256(key, message), signature);
            }

            if (!matched)
            {
                throw new WebhookVerificationException(WebhookVerificationReason.InvalidSignature, "The alert signature does not match the secret.");
            }

            // 4. Only now parse the authenticated body.
            return AlertFactory.Create(ParseBody(rawBody));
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
