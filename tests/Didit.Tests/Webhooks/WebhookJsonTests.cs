using System.Text.Json;
using Didit.Internal;
using Xunit;

namespace Didit.Tests.Webhooks
{
    /// <summary>The whole-number reader checks the decimal text exactly, so nothing is rounded through a double.</summary>
    public sealed class WebhookJsonTests
    {
        [Theory]
        [InlineData("92", 92L)]
        [InlineData("92.0", 92L)]
        [InlineData("9.2e1", 92L)]
        [InlineData("9.2E+1", 92L)]
        [InlineData("920e-1", 92L)]
        [InlineData("92.000000000000000000000", 92L)]
        [InlineData("-92.0", -92L)]
        [InlineData("0.0", 0L)]
        [InlineData("-0.0", 0L)]
        [InlineData("0e999999999999999999999", 0L)]
        [InlineData("9007199254740993.0", 9007199254740993L)]
        [InlineData("9223372036854775807.0", long.MaxValue)]
        [InlineData("-9223372036854775808.0", long.MinValue)]
        [InlineData("9.223372036854775807e18", long.MaxValue)]
        public void ReadsAnExactlyWholeNumber(string token, long expected)
        {
            Assert.Equal(expected, Read(token));
        }

        [Theory]
        [InlineData("92.5")]
        [InlineData("92.000000000000001")]
        [InlineData("9.21e1")]
        [InlineData("1e-1")]
        [InlineData("9223372036854775808.0")]
        [InlineData("-9223372036854775809.0")]
        [InlineData("1e19")]
        [InlineData("1e999999999999999999999")]
        [InlineData("1e-999999999999999999999")]
        public void NeverRoundsAFractionOrAnOutOfRangeValue(string token)
        {
            Assert.Null(Read(token));
        }

        private static long? Read(string token)
        {
            using var document = JsonDocument.Parse("{\"n\":" + token + "}");
            return WebhookJson.GetInt64(document.RootElement, "n", WebhookSignature.RawBody);
        }
    }
}
