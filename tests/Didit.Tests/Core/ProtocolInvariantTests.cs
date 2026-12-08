using System;
#if NET8_0_OR_GREATER
using System.Buffers;
#endif
using System.Collections.Generic;
using System.Globalization;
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

        [Property]
        public bool Arbitrary_single_bit_tamper_in_payload_key_or_mac_is_rejected(byte[] message, byte[] key, uint index, byte bit)
        {
            var payload = message.Length == 0 ? new byte[] { 0x42 } : (byte[])message.Clone();
            var secret = key.Length == 0 ? new byte[] { 0x24 } : (byte[])key.Clone();
            var signature = WebhookCrypto.HmacSha256(secret, payload);
            var mask = (byte)(1 << (bit & 7));

            var payloadIdx = (int)(index % (uint)payload.Length);
            payload[payloadIdx] ^= mask;
            var payloadRejected = !WebhookCrypto.Matches(WebhookCrypto.HmacSha256(secret, payload), signature);
            payload[payloadIdx] ^= mask;

            var sigIdx = (int)(index % (uint)signature.Length);
            signature[sigIdx] ^= mask;
            var sigRejected = !WebhookCrypto.Matches(WebhookCrypto.HmacSha256(secret, payload), signature);
            signature[sigIdx] ^= mask;

            // Keys > 64 bytes are SHA-256 hashed before HMAC padding; keys <= 64 bytes affect key pad directly.
            var keyIdx = (int)(index % (uint)secret.Length);
            secret[keyIdx] ^= mask;
            var keyRejected = !WebhookCrypto.Matches(WebhookCrypto.HmacSha256(secret, payload), signature);
            secret[keyIdx] ^= mask;

            return payloadRejected && sigRejected && keyRejected;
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

            for (var length = 0; length <= 128; length++)
            {
                Assert.Equal(length == 64, WebhookCrypto.ParseSignature(new string('a', length)) is not null);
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
        public bool Subsecond_clock_skew_beyond_tolerance_is_rejected(ushort seconds)
        {
            var body = SessionBody(Timestamp);
            var headers = new Dictionary<string, string> { ["X-Signature"] = Hmac(Secret, body) };
            var tolerance = TimeSpan.FromSeconds(seconds);
            var pastEdge = DateTimeOffset.FromUnixTimeSeconds(Timestamp - seconds);
            var futureEdge = DateTimeOffset.FromUnixTimeSeconds(Timestamp + seconds);

            var okPast = DiditWebhooks.VerifyCore(Encoding.UTF8.GetBytes(body), null, Lookup(headers), new[] { Secret }, tolerance, false, pastEdge).IsBodyAuthenticated;
            var okFuture = DiditWebhooks.VerifyCore(Encoding.UTF8.GetBytes(body), null, Lookup(headers), new[] { Secret }, tolerance, false, futureEdge).IsBodyAuthenticated;
            var failPast = Reason(() => DiditWebhooks.VerifyCore(Encoding.UTF8.GetBytes(body), null, Lookup(headers), new[] { Secret }, tolerance, false, pastEdge.AddTicks(-1)))
                == WebhookVerificationReason.TimestampOutOfTolerance;
            var failFuture = Reason(() => DiditWebhooks.VerifyCore(Encoding.UTF8.GetBytes(body), null, Lookup(headers), new[] { Secret }, tolerance, false, futureEdge.AddTicks(1)))
                == WebhookVerificationReason.TimestampOutOfTolerance;

            return okPast && okFuture && failPast && failFuture;
        }

        [Property]
        public bool Malformed_or_mismatched_timestamp_header_is_rejected(string rawHeader)
        {
            var body = SessionBody(Timestamp);
            var trimmed = rawHeader?.Trim();
            if (string.IsNullOrEmpty(trimmed)
                || (long.TryParse(trimmed, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed)
                    && parsed == Timestamp))
            {
                return true;
            }

            var headers = new Dictionary<string, string>
            {
                ["X-Signature"] = Hmac(Secret, body),
                ["X-Timestamp"] = rawHeader!,
            };
            return Reason(() => VerifyAt(body, headers, Now)) == WebhookVerificationReason.TimestampMismatch;
        }

        [Fact]
        public void String_verify_event_survives_pooled_buffer_reuse()
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var firstBody = "{\"session_id\":\"sess_alpha_0001\",\"status\":\"Approved\",\"webhook_type\":\"status.updated\",\"timestamp\":" + Text(now) + ",\"vendor_data\":\"first-payload-value\"}";
            var firstHeaders = new Dictionary<string, string> { ["X-Signature"] = Hmac(Secret, firstBody) };

            var firstEvent = Assert.IsType<SessionStatusUpdatedEvent>(DiditWebhooks.Verify(firstBody, firstHeaders, Secret));

            // Subsequent same-size string verifications clear and reuse the pooled UTF-8 buffer.
            for (var i = 0; i < 8; i++)
            {
                var nextBody = "{\"session_id\":\"sess_other_999" + i.ToString(CultureInfo.InvariantCulture) + "\",\"status\":\"Declined\",\"webhook_type\":\"status.updated\",\"timestamp\":" + Text(now) + ",\"vendor_data\":\"other-payload-value\"}";
                var nextHeaders = new Dictionary<string, string> { ["X-Signature"] = Hmac(Secret, nextBody) };
                var nextEvent = Assert.IsType<SessionStatusUpdatedEvent>(DiditWebhooks.Verify(nextBody, nextHeaders, Secret));
                Assert.Equal("Declined", nextEvent.Status);
            }

            Assert.Equal("sess_alpha_0001", firstEvent.SessionId);
            Assert.Equal("Approved", firstEvent.Status);
            Assert.Equal("status.updated", firstEvent.WebhookType);
            Assert.Equal("first-payload-value", firstEvent.Payload.GetProperty("vendor_data").GetString());
        }

        [Property]
        public bool Canonical_v2_verifies_across_whitespace_and_key_order(string extra, int number, bool flag)
        {
            var payloadA = "{\"z\":" + JsonSerializer.Serialize(extra) + ",\"a\":" + number.ToString(CultureInfo.InvariantCulture)
                + ",\"flag\":" + (flag ? "true" : "false") + ",\"timestamp\":" + Text(Timestamp) + "}";
            var payloadB = "{\n  \"timestamp\" : " + Text(Timestamp) + " ,\n  \"flag\" : " + (flag ? "true" : "false")
                + " ,\n  \"a\" : " + number.ToString(CultureInfo.InvariantCulture) + " ,\n  \"z\" : " + JsonSerializer.Serialize(extra) + "\n}";

            var canonicalA = DiditWebhooks.Canonicalize(payloadA);
            var canonicalB = DiditWebhooks.Canonicalize(payloadB);
            if (canonicalA != canonicalB)
            {
                return false;
            }

#if NET8_0_OR_GREATER
            using (var doc = JsonDocument.Parse(payloadB))
            {
                if (!WebhookCanonicalJson.TryCanonicalizeToPooledUtf8(doc.RootElement, out var rented, out var len))
                {
                    return false;
                }

                try
                {
                    var expectedUtf8 = Encoding.UTF8.GetBytes(canonicalA);
                    if (!rented.AsSpan(0, len).SequenceEqual(expectedUtf8))
                    {
                        return false;
                    }
                }
                finally
                {
                    ArrayPool<byte>.Shared.Return(rented);
                }
            }
#endif

            var headers = new Dictionary<string, string>
            {
                ["X-Signature-V2"] = Hmac(Secret, canonicalA),
            };
            return VerifyAt(payloadB, headers, Now).VerifiedBy == WebhookSignature.Canonical;
        }

        [Property]
        public bool Secret_rotation_accepts_current_or_previous_and_rejects_unrelated(string extra)
        {
            var body = "{\"timestamp\":" + Text(Timestamp) + ",\"data\":" + JsonSerializer.Serialize(extra) + "}";
            var secrets = new[] { Secret, OtherSecret };
            var byCurrent = new Dictionary<string, string> { ["X-Signature"] = Hmac(Secret, body) };
            var byPrevious = new Dictionary<string, string> { ["X-Signature-Previous"] = Hmac(OtherSecret, body) };
            var byUnknown = new Dictionary<string, string> { ["X-Signature"] = Hmac("whsec_test_unrelated_secret_value", body) };

            return VerifyAt(body, byCurrent, Now, secrets: secrets).IsBodyAuthenticated
                && VerifyAt(body, byPrevious, Now, secrets: secrets).IsBodyAuthenticated
                && Reason(() => VerifyAt(body, byUnknown, Now, secrets: secrets)) == WebhookVerificationReason.InvalidSignature;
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
                && actual <= TimeSpan.FromSeconds(8)
                && actual >= client.Pipeline.Backoff(Math.Max(0, n - 1));
        }

        [Property]
        public bool Retry_after_seconds_and_http_dates_are_always_bounded_to_sixty_seconds(ushort rawSeconds, short deltaSeconds)
        {
            using var client = TestClients.Create(new MockHttpHandler());
            var now = DateTimeOffset.FromUnixTimeSeconds(Timestamp);
            client.Pipeline.UtcNow = () => now;

            var numericHeaders = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Retry-After"] = new[] { rawSeconds.ToString(CultureInfo.InvariantCulture) },
            };
            var numericDelay = client.Pipeline.RetryDelay(0, numericHeaders);
            var expectedNumeric = rawSeconds >= 60 ? TimeSpan.FromSeconds(60) : TimeSpan.FromSeconds(rawSeconds);

            var dateHeaders = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Retry-After"] = new[] { now.AddSeconds(deltaSeconds).ToString("R", CultureInfo.InvariantCulture) },
            };
            var dateDelay = client.Pipeline.RetryDelay(0, dateHeaders);
            var expectedDate = deltaSeconds <= 0
                ? TimeSpan.Zero
                : deltaSeconds >= 60 ? TimeSpan.FromSeconds(60) : TimeSpan.FromSeconds(deltaSeconds);

            return numericDelay == expectedNumeric && dateDelay == expectedDate;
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

            Assert.True(HttpPipeline.IsInProgressConflict(409, Encoding.UTF8.GetBytes("{\"code\":\"idempotency_key_in_progress\"}")));
            Assert.False(HttpPipeline.IsInProgressConflict(409, Encoding.UTF8.GetBytes("{\"code\":\"idempotency_key_reused\"}")));
            Assert.False(HttpPipeline.IsInProgressConflict(400, Encoding.UTF8.GetBytes("{\"code\":\"idempotency_key_in_progress\"}")));
            Assert.False(HttpPipeline.IsInProgressConflict(409, Encoding.UTF8.GetBytes("{truncated")));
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
        public bool Truncated_errors_preserve_status_and_redact_the_key(byte[] suffix, byte statusOffset)
        {
            var status = 400 + (statusOffset % 200);
            var body = Encoding.UTF8.GetBytes("{\"detail\":\"" + TestClients.ApiKey + Convert.ToBase64String(suffix));
            var headers = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["X-Echo"] = new[] { "prefix-" + TestClients.ApiKey + "-suffix" },
            };
            var error = ErrorFactory.CreateStatusException(status, null, body, headers, TestClients.ApiKey, TestClients.ApiKey);

            var expectedType = status switch
            {
                400 => typeof(BadRequestException),
                401 => typeof(AuthenticationException),
                403 => typeof(PermissionDeniedException),
                404 => typeof(NotFoundException),
                409 => typeof(ConflictException),
                422 => typeof(UnprocessableEntityException),
                429 => typeof(RateLimitException),
                >= 500 => typeof(InternalServerException),
                _ => typeof(ApiStatusException),
            };

            return error.GetType() == expectedType
                && error.StatusCode == status
                && error.Body is null
                && error.RequestId == "[redacted]"
                && error.Message.IndexOf(TestClients.ApiKey, StringComparison.Ordinal) < 0
                && error.RawBody!.IndexOf(TestClients.ApiKey, StringComparison.Ordinal) < 0
                && error.Headers["X-Echo"][0].IndexOf(TestClients.ApiKey, StringComparison.Ordinal) < 0;
        }
    }
}
