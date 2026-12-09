using System;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Didit.Internal
{
    /// <summary>Lenient readers for webhook payloads: a missing field, or one of an unexpected JSON type, reads as <c>null</c>.</summary>
    internal static class WebhookJson
    {
        public static string? GetString(JsonElement payload, string name) =>
            TryGet(payload, name, out var value) && value.ValueKind == JsonValueKind.String ? ReadString(value) : null;

        /// <summary>
        /// A whole number. <c>92</c>, <c>92.0</c> and <c>9.2e1</c> all read as 92, because V2 canonicalization signs them as the
        /// same value. The decimal text is checked exactly, never through a <see cref="double"/>: a fraction (<c>92.5</c>,
        /// <c>92.000000000000001</c>) or a value outside the <see cref="long"/> range reads as <c>null</c>, and a large whole value
        /// such as <c>9007199254740993.0</c> keeps every digit.
        /// </summary>
        public static long? GetInt64(JsonElement payload, string name)
        {
            if (!TryGet(payload, name, out var value) || value.ValueKind != JsonValueKind.Number)
            {
                return null;
            }

            if (value.TryGetInt64(out var number))
            {
                return number;
            }

            // Not an integer token: accept it only when its decimal value is exactly a whole number in range.
            return ParseWholeNumber(value.GetRawText());
        }

        /// <summary>Reads a JSON number token (<c>-?int(.frac)?([eE][+-]?exp)?</c>) as a <see cref="long"/> when it is exactly whole.</summary>
        internal static long? ParseWholeNumber(string token)
        {
            var i = 0;
            var negative = i < token.Length && token[i] == '-';
            if (negative)
            {
                i++;
            }

            var digits = new StringBuilder(token.Length);
            var fractionDigits = 0;
            var seenPoint = false;
            for (; i < token.Length; i++)
            {
                var c = token[i];
                if (c >= '0' && c <= '9')
                {
                    digits.Append(c);
                    if (seenPoint)
                    {
                        fractionDigits++;
                    }
                }
                else if (c == '.' && !seenPoint)
                {
                    seenPoint = true;
                }
                else
                {
                    break;
                }
            }

            if (digits.Length == 0)
            {
                return null;
            }

            // The exponent, saturated: any magnitude past this bound already decides the answer.
            const long ExponentBound = 1_000_000_000L;
            long exponent = 0;
            if (i < token.Length)
            {
                if (token[i] != 'e' && token[i] != 'E')
                {
                    return null;
                }

                i++;
                var negativeExponent = false;
                if (i < token.Length && (token[i] == '+' || token[i] == '-'))
                {
                    negativeExponent = token[i] == '-';
                    i++;
                }

                if (i == token.Length)
                {
                    return null;
                }

                for (; i < token.Length; i++)
                {
                    var c = token[i];
                    if (c < '0' || c > '9')
                    {
                        return null;
                    }

                    exponent = Math.Min(exponent * 10 + (c - '0'), ExponentBound);
                }

                if (negativeExponent)
                {
                    exponent = -exponent;
                }
            }

            // Significant digits only: drop leading zeros, then move trailing zeros into the exponent.
            var start = 0;
            while (start < digits.Length && digits[start] == '0')
            {
                start++;
            }

            if (start == digits.Length)
            {
                return 0; // Zero, whatever its spelling (0.0, -0.0, 0e999999).
            }

            var end = digits.Length;
            while (digits[end - 1] == '0')
            {
                end--;
            }

            exponent += (digits.Length - end) - fractionDigits;
            if (exponent < 0)
            {
                return null; // A nonzero digit sits after the decimal point.
            }

            var significant = end - start;
            if (significant + exponent > 19)
            {
                return null; // At least 20 digits: outside the long range.
            }

            var text = (negative ? "-" : string.Empty) + digits.ToString(start, significant) + new string('0', (int)exponent);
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
