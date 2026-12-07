using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Didit.Internal;
using Didit.Tests.Support;
using FsCheck.Xunit;
using Xunit;
using static Didit.Tests.Webhooks.WebhookTestSupport;

namespace Didit.Tests.Core
{
    public sealed class ProtocolInvariantTests
    {
        [Property]
        public bool Binary_hmac_matches_the_platform(byte[] message, byte[] key)
        {
            using var reference = new HMACSHA256(key);
            return WebhookCrypto.Matches(WebhookCrypto.HmacSha256(key, message), reference.ComputeHash(message));
        }

        [Fact]
        public void Every_single_bit_change_in_the_fixture_is_rejected()
        {
            var message = Encoding.UTF8.GetBytes("signed delivery \u2603");
            var key = Encoding.UTF8.GetBytes(Secret);
            var signature = WebhookCrypto.HmacSha256(key, message);
            foreach (var input in new[] { message, key, signature })
            {
                for (var i = 0; i < input.Length; i++)
                {
                    for (var bit = 0; bit < 8; bit++)
                    {
                        var mask = (byte)(1 << bit);
                        input[i] ^= mask;
                        Assert.False(WebhookCrypto.Matches(WebhookCrypto.HmacSha256(key, message), signature));
                        input[i] ^= mask;
                    }
                }
            }
        }

        [Fact]
        public void Every_ascii_character_at_every_signature_position_obeys_lowercase_hex()
        {
            var input = new string('0', 64).ToCharArray();
            for (var i = 0; i < input.Length; i++)
            {
                for (var c = 0; c < 128; c++)
                {
                    input[i] = (char)c;
                    var valid = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f');
                    Assert.Equal(valid, WebhookCrypto.ParseSignature(new string(input)) is not null);
                }

                input[i] = '0';
            }
        }

        [Property]
        public bool Signed_utf8_accepts_both_edges_of_the_window(string extra, ushort seconds)
        {
            var body = "{\"timestamp\":" + Text(Timestamp) + ",\"送信\":" + JsonSerializer.Serialize(extra) + "}";
            var headers = new Dictionary<string, string> { ["X-Signature"] = Hmac(Secret, body) };
            var tolerance = TimeSpan.FromSeconds(seconds);
            foreach (var direction in new[] { -1, 1 })
            {
                var edge = Timestamp + (direction * seconds);
                if (!VerifyAt(body, headers, edge, tolerance: tolerance).IsBodyAuthenticated
                    || Reason(() => VerifyAt(body, headers, edge + direction, tolerance: tolerance)) != WebhookVerificationReason.TimestampOutOfTolerance)
                {
                    return false;
                }
            }

            return true;
        }

        [Property]
        public bool Backoff_envelope_is_monotone_and_capped(int attempt, ushort fraction)
        {
            using var client = TestClients.Create(new MockHttpHandler());
            client.Pipeline.Jitter = () => fraction / 65536.0;
            var n = attempt & int.MaxValue;
            var actual = client.Pipeline.Backoff(n);
            var cap = TimeSpan.FromMilliseconds(500 * (1 << Math.Min(n, 4)));
            return actual.Ticks == (long)(cap.Ticks * client.Pipeline.Jitter())
                && actual >= client.Pipeline.Backoff(Math.Max(0, n - 1));
        }

        [Theory]
        [InlineData(0, 250)]
        [InlineData(3, 2000)]
        [InlineData(4, 4000)]
        [InlineData(41, 4000)]
        [InlineData(1024, 4000)]
        [InlineData(int.MaxValue, 4000)]
        public void Fixed_jitter_backoff_stays_at_half_the_cap(int attempt, int milliseconds)
        {
            using var client = TestClients.Create(new MockHttpHandler());
            client.Pipeline.Jitter = () => 0.5;
            Assert.Equal(TimeSpan.FromMilliseconds(milliseconds), client.Pipeline.Backoff(attempt));
        }

        [Fact]
        public void Every_client_and_server_error_obeys_the_retry_method_matrix()
        {
            foreach (var method in new[] { HttpMethod.Get, HttpMethod.Put, HttpMethod.Head, HttpMethod.Delete, HttpMethod.Post, HttpMethods.Patch })
            {
                foreach (var keyed in new[] { false, true })
                {
                    for (var status = 400; status < 600; status++)
                    {
                        var safe = keyed || (method != HttpMethod.Post && method != HttpMethods.Patch);
                        var expected = status == 429 || (safe && (status == 408 || status >= 500));
                        Assert.Equal(expected, HttpPipeline.ShouldRetryStatus(method, status, keyed));
                    }
                }
            }
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(4)]
        [InlineData(50)]
        public async Task Exhausted_attempt_budget_sends_exactly_one_plus_retries(int retries)
        {
            var handler = new MockHttpHandler();
            for (var i = 0; i <= retries; i++)
            {
                handler.Enqueue(503, "{}");
            }

            using var client = TestClients.Create(handler, options => options.MaxRetries = retries);
            await Assert.ThrowsAsync<InternalServerException>(() => client.Sessions.ListAsync());
            Assert.Equal(retries + 1, handler.Requests.Count);
        }

        [Property]
        public bool Unknown_json_members_survive_deserialization(byte[] name, int[] values, string text, bool flag)
        {
            var field = "future_" + Convert.ToBase64String(name);
            var unknown = JsonSerializer.SerializeToElement(new { text, flag, values, missing = (string?)null });
            var json = JsonSerializer.SerializeToUtf8Bytes(new Dictionary<string, JsonElement> { [field] = unknown });
            var response = JsonSupport.Deserialize<SessionsCreateResponse>(json);
            return response!.AdditionalProperties![field].GetRawText() == unknown.GetRawText();
        }

        [Property]
        public bool Truncated_errors_preserve_status_and_redact_the_key(byte[] suffix)
        {
            var body = Encoding.UTF8.GetBytes("{\"detail\":\"" + TestClients.ApiKey + Convert.ToBase64String(suffix));
            var error = ErrorFactory.CreateStatusException(401, null, body,
                new Dictionary<string, IReadOnlyList<string>>(), TestClients.ApiKey, TestClients.ApiKey);
            return error is AuthenticationException && error.Body is null && error.RequestId == "[redacted]"
                && error.Message.IndexOf(TestClients.ApiKey, StringComparison.Ordinal) < 0
                && error.RawBody!.IndexOf(TestClients.ApiKey, StringComparison.Ordinal) < 0;
        }
    }
}
