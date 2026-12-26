using System;
using System.Globalization;
using System.Text.Json;

namespace Didit.Internal
{
    /// <summary>Lenient readers for webhook payloads: a missing field, or one of an unexpected JSON type, reads as <c>null</c>.</summary>
    internal static class WebhookJson
    {
        private static readonly char[] ExponentChars = { 'e', 'E' };

        public static string? GetString(JsonElement payload, string name) =>
            TryGet(payload, name, out var value) && value.ValueKind == JsonValueKind.String ? ReadString(value) : null;

        /// <summary>
        /// A whole number. <c>92</c>, <c>92.0</c> and <c>9.2e1</c> all read as 92, because V2 canonicalization signs them as the
        /// same value. The decimal text is checked exactly, never through a <see cref="double"/>: a fraction (<c>92.5</c>,
        /// <c>92.000000000000001</c>) or a value outside the <see cref="long"/> range reads as <c>null</c>, and a large whole value
        /// such as <c>9007199254740993.0</c> keeps every digit.
        /// </summary>
        public static long? GetInt64(JsonElement payload, string name, WebhookSignature verifiedBy)
        {
            if (!TryGet(payload, name, out var value) || value.ValueKind != JsonValueKind.Number)
            {
                return null;
            }

            if (value.TryGetInt64(out var number))
            {
                return number;
            }

            var token = value.GetRawText();
            long? exact = value.TryGetDouble(out var d) && Math.Floor(d) == d && d >= -9.2233720368547758E+18 && d < 9.2233720368547758E+18 ? (long)d : null;
            if (verifiedBy == WebhookSignature.Canonical)
            {
                // V2 signs decimal tokens after conversion to double. Do not expose a different
                // integer (or null) from the one authenticated by the canonical signature.
                var canonical = WebhookCanonicalJson.FormatNumber(token);
                long? signed = long.TryParse(canonical, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var integer)
                    ? integer
                    : null;
                if (exact != signed)
                {
                    throw new WebhookVerificationException(WebhookVerificationReason.InvalidSignature, "Canonicalization changed a whole-number webhook field.");
                }
            }

            return exact;
        }

        // JsonElement has already validated the number syntax. Move the decimal point using
        // the exponent and trailing zeros, without rounding or expanding a large exponent.
        private static long? ParseWholeNumber(string token)
        {
            var negative = token[0] == '-';
            var start = negative ? 1 : 0;
            var exponentAt = token.IndexOfAny(ExponentChars);
            var end = exponentAt < 0 ? token.Length : exponentAt;
            var mantissa = token.Substring(start, end - start);
            var point = mantissa.IndexOf('.');
            var fractionDigits = point < 0 ? 0 : mantissa.Length - point - 1;
            var digits = (point < 0 ? mantissa : mantissa.Remove(point, 1)).TrimStart('0');
            if (digits.Length == 0)
            {
                return 0;
            }

            var exponent = 0;
            if (exponentAt >= 0 && !int.TryParse(token.Substring(exponentAt + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out exponent))
            {
                return null;
            }

            var significant = digits.TrimEnd('0');
            var zeros = (long)exponent - fractionDigits + digits.Length - significant.Length;
            if (zeros < 0 || significant.Length + zeros > 19)
            {
                return null;
            }

            var text = (negative ? "-" : string.Empty) + significant + new string('0', (int)zeros);
            return long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var whole) ? whole : null;
        }

        public static double? GetDouble(JsonElement payload, string name) =>
            TryGet(payload, name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number)
                ? number
                : null;

        public static bool? GetBoolean(JsonElement payload, string name)
        {
            if (!TryGet(payload, name, out var value))
            {
                return null;
            }

            return value.ValueKind switch
            {
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => null,
            };
        }

        /// <summary>A string or a number, as text (money amounts arrive either way).</summary>
        public static string? GetStringOrNumber(JsonElement payload, string name)
        {
            if (!TryGet(payload, name, out var value))
            {
                return null;
            }

            return value.ValueKind switch
            {
                JsonValueKind.String => ReadString(value),
                JsonValueKind.Number => value.GetRawText(),
                _ => null,
            };
        }

        /// <summary>Any JSON value except <c>null</c>.</summary>
        public static JsonElement? GetElement(JsonElement payload, string name) =>
            TryGet(payload, name, out var value) && value.ValueKind != JsonValueKind.Null && value.ValueKind != JsonValueKind.Undefined
                ? value
                : null;

        /// <summary>A JSON object, or <c>null</c>.</summary>
        public static JsonElement? GetObject(JsonElement payload, string name) =>
            TryGet(payload, name, out var value) && value.ValueKind == JsonValueKind.Object ? value : null;

        public static string? ReadString(JsonElement value)
        {
            try
            {
                return value.GetString();
            }
            catch (InvalidOperationException ex) when (ex is not ObjectDisposedException)
            {
                // Not valid Unicode.
                return null;
            }
        }

        private static bool TryGet(JsonElement payload, string name, out JsonElement value)
        {
            if (payload.ValueKind == JsonValueKind.Object)
            {
                return payload.TryGetProperty(name, out value);
            }

            value = default;
            return false;
        }
    }
}
