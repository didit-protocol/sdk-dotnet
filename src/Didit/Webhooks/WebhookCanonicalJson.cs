using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Text.Json;

namespace Didit.Internal
{
    /// <summary>
    /// The canonical JSON that <c>X-Signature-V2</c> signs (DESIGN.md 9.2): the output of Python's
    /// <c>json.dumps(value, sort_keys=True, separators=(",", ":"), ensure_ascii=False)</c> after the backend's
    /// <c>shorten_floats</c>.
    /// </summary>
    internal static class WebhookCanonicalJson
    {
        // Python's json module has no fixed depth limit; System.Text.Json defaults to 64.
        public static readonly JsonDocumentOptions DocumentOptions = new() { MaxDepth = 512 };

        public static readonly JsonReaderOptions ReaderOptions = new() { MaxDepth = 512 };

        private const string HexDigits = "0123456789abcdef";

        private static readonly char[] ExponentChars = { 'E', 'e' };

        public static string Canonicalize(JsonElement value)
        {
            var sink = new StringBuilderSink(new StringBuilder(256));
            Write(ref sink, value);
            return sink.ToString();
        }

#if NET8_0_OR_GREATER
        /// <summary>
        /// Writes canonical JSON directly as UTF-8 into a pooled buffer, returning the rented array and written byte count.
        /// Callers must return the rented array to <see cref="ArrayPool{T}.Shared"/>.
        /// </summary>
        public static bool TryCanonicalizeToPooledUtf8(JsonElement value, out byte[] buffer, out int length)
        {
            var writer = new PooledUtf8Writer(512);
            try
            {
                Write(ref writer, value);
                buffer = writer.Detach(out length);
                return true;
            }
            catch (JsonException)
            {
                writer.Dispose();
                buffer = Array.Empty<byte>();
                length = 0;
                return false;
            }
            catch
            {
                writer.Dispose();
                throw;
            }
        }
#endif

        /// <summary>Compares strings by Unicode code point, the order of Python's <c>sorted()</c> on <c>str</c>.</summary>
        public static int CompareCodePoints(string left, string right)
        {
            var length = Math.Min(left.Length, right.Length);
            for (var i = 0; i < length; i++)
            {
                var a = left[i];
                var b = right[i];
                if (a != b)
                {
                    return CodePointRank(a) - CodePointRank(b);
                }
            }

            return left.Length - right.Length;
        }

        /// <summary>Formats a JSON number token the way the backend writes it after <c>shorten_floats</c>.</summary>
        public static string FormatNumber(string token)
        {
            foreach (var c in token)
            {
                if (c == '.' || c == 'e' || c == 'E')
                {
                    return FormatFloat(ParseDouble(token));
                }
            }

            // A JSON integer token is already in Python's int form, except for negative zero.
            return token == "-0" ? "0" : token;
        }

        /// <summary>Formats a double like the backend: integral values as integers, others in Python <c>repr</c> form.</summary>
        public static string FormatFloat(double value)
        {
            if (double.IsNaN(value))
            {
                return "NaN";
            }

            if (double.IsInfinity(value))
            {
                return value > 0 ? "Infinity" : "-Infinity";
            }

            if (Math.Floor(value) == value)
            {
                return new BigInteger(value).ToString(CultureInfo.InvariantCulture);
            }

            ShortestDigits(Math.Abs(value), out var digits, out var point);
            var builder = new StringBuilder(32);
            if (value < 0)
            {
                builder.Append('-');
            }

            // Python repr: value = 0.<digits> * 10^point; scientific when the exponent (point - 1) is below -4 or at least 16.
            if (point <= -4 || point > 16)
            {
                builder.Append(digits[0]);
                if (digits.Length > 1)
                {
                    builder.Append('.').Append(digits, 1, digits.Length - 1);
                }

                var exponent = point - 1;
                builder.Append('e').Append(exponent < 0 ? '-' : '+');
                var magnitude = Math.Abs(exponent);
                if (magnitude < 10)
                {
                    builder.Append('0');
                }

                builder.Append(magnitude.ToString(CultureInfo.InvariantCulture));
            }
            else if (point <= 0)
            {
                builder.Append("0.").Append('0', -point).Append(digits);
            }
            else if (point >= digits.Length)
            {
                builder.Append(digits).Append('0', point - digits.Length).Append(".0");
            }
            else
            {
                builder.Append(digits, 0, point).Append('.').Append(digits, point, digits.Length - point);
            }

            return builder.ToString();
        }

        private static void Write<TSink>(ref TSink sink, JsonElement value)
            where TSink : struct, ICanonicalSink
        {
            switch (value.ValueKind)
            {
                case JsonValueKind.Object:
                    WriteObject(ref sink, value);
                    break;
                case JsonValueKind.Array:
                    sink.WriteAsciiChar('[');
                    var first = true;
                    foreach (var item in value.EnumerateArray())
                    {
                        if (!first)
                        {
                            sink.WriteAsciiChar(',');
                        }

                        first = false;
                        Write(ref sink, item);
                    }

                    sink.WriteAsciiChar(']');
                    break;
                case JsonValueKind.String:
                    WriteString(ref sink, ReadString(value));
                    break;
                case JsonValueKind.Number:
                    sink.WriteAscii(FormatNumber(value.GetRawText()));
                    break;
                case JsonValueKind.True:
                    sink.WriteAscii("true");
                    break;
                case JsonValueKind.False:
                    sink.WriteAscii("false");
                    break;
                case JsonValueKind.Null:
                    sink.WriteAscii("null");
                    break;
                default:
                    throw new ArgumentException("The JSON value is undefined.", nameof(value));
            }
        }

        private static void WriteObject<TSink>(ref TSink sink, JsonElement value)
            where TSink : struct, ICanonicalSink
        {
            var properties = CollectSortedProperties(value);
            sink.WriteAsciiChar('{');
            for (var i = 0; i < properties.Count; i++)
            {
                if (i > 0)
                {
                    sink.WriteAsciiChar(',');
                }

                WriteString(ref sink, properties[i].Key);
                sink.WriteAsciiChar(':');
                Write(ref sink, properties[i].Value);
            }

            sink.WriteAsciiChar('}');
        }

        private static List<KeyValuePair<string, JsonElement>> CollectSortedProperties(JsonElement value)
        {
            // Duplicate keys keep the last value, like a Python dict.
            var properties = new List<KeyValuePair<string, JsonElement>>();
            Dictionary<string, int>? positions = null;
            foreach (var property in value.EnumerateObject())
            {
                var name = ReadName(property);
                if (positions is not null)
                {
                    if (positions.TryGetValue(name, out var position))
                    {
                        properties[position] = new KeyValuePair<string, JsonElement>(name, property.Value);
                    }
                    else
                    {
                        positions[name] = properties.Count;
                        properties.Add(new KeyValuePair<string, JsonElement>(name, property.Value));
                    }
                }
                else
                {
                    var found = -1;
                    for (var i = 0; i < properties.Count; i++)
                    {
                        if (string.Equals(properties[i].Key, name, StringComparison.Ordinal))
                        {
                            found = i;
                            break;
                        }
                    }

                    if (found >= 0)
                    {
                        properties[found] = new KeyValuePair<string, JsonElement>(name, property.Value);
                    }
                    else
                    {
                        properties.Add(new KeyValuePair<string, JsonElement>(name, property.Value));
                        if (properties.Count > 8)
                        {
                            positions = new Dictionary<string, int>(properties.Count * 2, StringComparer.Ordinal);
                            for (var i = 0; i < properties.Count; i++)
                            {
                                positions[properties[i].Key] = i;
                            }
                        }
                    }
                }
            }

            if (properties.Count > 1)
            {
                properties.Sort((left, right) => CompareCodePoints(left.Key, right.Key));
            }

            return properties;
        }

        private static void WriteString<TSink>(ref TSink sink, string value)
            where TSink : struct, ICanonicalSink
        {
            sink.WriteAsciiChar('"');
            var start = 0;
            for (var i = 0; i < value.Length; i++)
            {
                var c = value[i];
                if (c >= ' ' && c != '"' && c != '\\')
                {
                    continue;
                }

                if (i > start)
                {
                    sink.WriteSegment(value, start, i - start);
                }

                switch (c)
                {
                    case '"':
                        sink.WriteAscii("\\\"");
                        break;
                    case '\\':
                        sink.WriteAscii("\\\\");
                        break;
                    case '\n':
                        sink.WriteAscii("\\n");
                        break;
                    case '\r':
                        sink.WriteAscii("\\r");
                        break;
                    case '\t':
                        sink.WriteAscii("\\t");
                        break;
                    case '\b':
                        sink.WriteAscii("\\b");
                        break;
                    case '\f':
                        sink.WriteAscii("\\f");
                        break;
                    default:
                        sink.WriteAscii("\\u00");
                        sink.WriteAsciiChar(HexDigits[c >> 4]);
                        sink.WriteAsciiChar(HexDigits[c & 0xF]);
                        break;
                }

                start = i + 1;
            }

            if (start < value.Length)
            {
                sink.WriteSegment(value, start, value.Length - start);
            }

            sink.WriteAsciiChar('"');
        }

        private interface ICanonicalSink
        {
            void WriteAsciiChar(char c);

            void WriteAscii(string text);

            void WriteSegment(string text, int start, int length);
        }

        private readonly struct StringBuilderSink : ICanonicalSink
        {
            private readonly StringBuilder _builder;

            public StringBuilderSink(StringBuilder builder) => _builder = builder;

            public void WriteAsciiChar(char c) => _builder.Append(c);

            public void WriteAscii(string text) => _builder.Append(text);

            public void WriteSegment(string text, int start, int length) => _builder.Append(text, start, length);

            public override string ToString() => _builder.ToString();
        }

#if NET8_0_OR_GREATER
        private struct PooledUtf8Writer : ICanonicalSink
        {
            private byte[] _buffer;
            private int _length;

            public PooledUtf8Writer(int initialCapacity)
            {
                _buffer = ArrayPool<byte>.Shared.Rent(initialCapacity);
                _length = 0;
            }

            public void WriteAsciiChar(char c)
            {
                Ensure(1);
                _buffer[_length++] = (byte)c;
            }

            public void WriteAscii(string text)
            {
                Ensure(text.Length);
                for (var i = 0; i < text.Length; i++)
                {
                    _buffer[_length++] = (byte)text[i];
                }
            }

            public void WriteSegment(string text, int start, int length)
            {
                var chars = text.AsSpan(start, length);
                var needed = chars.Length <= 256
                    ? Encoding.UTF8.GetMaxByteCount(chars.Length)
                    : Encoding.UTF8.GetByteCount(chars);
                Ensure(needed);
                _length += Encoding.UTF8.GetBytes(chars, _buffer.AsSpan(_length));
            }

            public byte[] Detach(out int length)
            {
                length = _length;
                var detached = _buffer;
                _buffer = Array.Empty<byte>();
                _length = 0;
                return detached;
            }

            public void Dispose()
            {
                if (_buffer.Length > 0)
                {
                    _buffer.AsSpan(0, _length).Clear();
                    ArrayPool<byte>.Shared.Return(_buffer);
                    _buffer = Array.Empty<byte>();
                    _length = 0;
                }
            }

            private void Ensure(int additional)
            {
                var needed = _length + additional;
                if (needed <= _buffer.Length)
                {
                    return;
                }

                var nextSize = Math.Max(_buffer.Length * 2, needed);
                var next = ArrayPool<byte>.Shared.Rent(nextSize);
                Buffer.BlockCopy(_buffer, 0, next, 0, _length);
                _buffer.AsSpan(0, _length).Clear();
                ArrayPool<byte>.Shared.Return(_buffer);
                _buffer = next;
            }
        }
#endif

        private static string ReadString(JsonElement value)
        {
            try
            {
                return value.GetString() ?? string.Empty;
            }
            catch (InvalidOperationException ex) when (ex is not ObjectDisposedException)
            {
                throw new JsonException("The JSON contains a string that is not valid Unicode.", ex);
            }
        }

        private static string ReadName(JsonProperty property)
        {
            try
            {
                return property.Name;
            }
            catch (InvalidOperationException ex) when (ex is not ObjectDisposedException)
            {
                throw new JsonException("The JSON contains a property name that is not valid Unicode.", ex);
            }
        }

        // Maps UTF-16 code units so that ordinal comparison matches code point order: surrogates (U+D800..U+DFFF,
        // always part of a code point above U+FFFF) rank after U+E000..U+FFFF.
        private static int CodePointRank(char c) => c >= '\uE000' ? c - 0x800 : c >= '\uD800' ? c + 0x2000 : c;

        private static double ParseDouble(string token)
        {
#if NETCOREAPP3_0_OR_GREATER
            // Correctly rounded since .NET Core 3.0; out-of-range values become infinities, as in Python.
            return double.Parse(token, NumberStyles.Float, CultureInfo.InvariantCulture);
#else
            return WebhookFloat.Parse(token);
#endif
        }

        // The shortest decimal digits that round-trip to the value (Python repr), as value = 0.<digits> * 10^point.
        private static void ShortestDigits(double value, out string digits, out int point)
        {
#if NETCOREAPP3_0_OR_GREATER
            // "R" is the shortest round-trip form since .NET Core 3.0.
            ParseDigits(value.ToString("R", CultureInfo.InvariantCulture), out digits, out point);
#else
            WebhookFloat.ShortestDigits(value, out digits, out point);
#endif
        }

        // Splits a positive formatted double ("123.45", "1.5E-07", "1.000E+005") into significant digits and point position.
        private static void ParseDigits(string text, out string digits, out int point)
        {
            var exponentAt = text.IndexOfAny(ExponentChars);
            var mantissa = exponentAt < 0 ? text : text.Substring(0, exponentAt);
            var exponent = exponentAt < 0
                ? 0
                : int.Parse(text.Substring(exponentAt + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
            var dot = mantissa.IndexOf('.');
            var integerPart = dot < 0 ? mantissa : mantissa.Substring(0, dot);
            var all = dot < 0 ? mantissa : integerPart + mantissa.Substring(dot + 1);
            point = integerPart.Length + exponent;

            var leading = 0;
            while (leading < all.Length && all[leading] == '0')
            {
                leading++;
            }

            point -= leading;
            digits = all.Substring(leading).TrimEnd('0');
            if (digits.Length == 0)
            {
                digits = "0";
                point = 1;
            }
        }
    }
}
