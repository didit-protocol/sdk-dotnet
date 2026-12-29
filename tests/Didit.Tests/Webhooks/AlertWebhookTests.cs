using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Xunit;
using static Didit.Tests.Webhooks.WebhookTestSupport;

namespace Didit.Tests.Webhooks
{
    /// <summary>Alert webhooks (<c>alert.*</c>): the signature of DESIGN.md 9.5 and the typed alerts.</summary>
    public sealed class AlertWebhookTests
    {
        // A delivery signed two seconds after the first example's created_at, verified ten seconds later.
        private const long SignedAt = 1795594502;
        private const long VerifiedAt = SignedAt + 10;

        private static readonly string[] AlertTypes =
        {
            "alert.verification.in_review", "alert.business_verification.in_review", "alert.transaction.held",
            "alert.aml.monitoring_hit", "alert.billing.low_balance", "alert.billing.bank_connections_ending",
            "alert.billing.autorefill_failed", "alert.billing.backup_card_charged", "alert.webhook.delivery_failing",
            "alert.service.degraded", "alert.service.recovered", "alert.test",
        };

        private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

        public static IEnumerable<object[]> Examples => AlertExamples.All.Select(e => new object[] { e.Key });

        [Fact]
        public void TheFixtureHoldsOnePublishedExamplePerAlertType()
        {
            Assert.Equal(AlertTypes.OrderBy(t => t, StringComparer.Ordinal), AlertExamples.All.Keys.OrderBy(t => t, StringComparer.Ordinal));
            foreach (var example in AlertExamples.All)
            {
                using var document = JsonDocument.Parse(example.Value);
                Assert.Equal(example.Key, document.RootElement.GetProperty("webhook_type").GetString());
            }
        }

        [Fact]
        public void TheFixtureMatchesTheSpecExamplesOnceTheContractIsSynced()
        {
            // The alert family reaches openapi/verification.json through the spec sync. From then on the fixture must
            // equal the published examples; until then this checks that the copy has none that disagree.
            var path = Path.Combine(AppContext.BaseDirectory, "openapi", "verification.json");
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            if (!document.RootElement.TryGetProperty("x-webhooks", out var webhooks))
            {
                return;
            }

            foreach (var webhook in webhooks.EnumerateObject().Where(w => w.Name.StartsWith("alert.", StringComparison.Ordinal)))
            {
                var example = webhook.Value.GetProperty("post").GetProperty("requestBody").GetProperty("content")
                    .GetProperty("application/json").GetProperty("example");
                Assert.True(AlertExamples.All.ContainsKey(webhook.Name), webhook.Name + " has no example in the fixture");
                Assert.True(JsonElementEquals(example, Parse(AlertExamples.All[webhook.Name])), webhook.Name + " differs from the spec example");
            }
        }

        [Fact]
        public void SignatureIsHexHmacOfTimestampPeriodRawBody()
        {
            // Computed independently with Python: hmac.new(secret, b"1795594502." + body, sha256).hexdigest().
            var body = AlertExamples.All["alert.verification.in_review"];
            Assert.Equal("cc7ffb2bf68c8282dca23ee1bb26697a68a759fb851fc48e5e355659ec316f74", AlertSignature(body, SignedAt));

            var alert = VerifyAlertAt(body, new Dictionary<string, string>
            {
                ["X-Timestamp"] = "1795594502",
                ["X-Signature-V2"] = "cc7ffb2bf68c8282dca23ee1bb26697a68a759fb851fc48e5e355659ec316f74",
            });

            Assert.IsType<VerificationInReviewAlert>(alert);
        }

        [Theory]
        [MemberData(nameof(Examples))]
        public void EveryPublishedExampleVerifiesAsItsType(string webhookType)
        {
            var body = AlertExamples.All[webhookType];
            var alert = VerifyAlertAt(body, AlertHeaders(body));

            Assert.Equal(webhookType, alert.WebhookType);
            Assert.IsNotType<UnknownAlert>(alert);
            Assert.Equal(webhookType switch
            {
                "alert.verification.in_review" => typeof(VerificationInReviewAlert),
                "alert.business_verification.in_review" => typeof(BusinessVerificationInReviewAlert),
                "alert.transaction.held" => typeof(TransactionHeldAlert),
                "alert.aml.monitoring_hit" => typeof(AmlMonitoringHitAlert),
                "alert.billing.low_balance" => typeof(BillingLowBalanceAlert),
                "alert.billing.bank_connections_ending" => typeof(BillingBankConnectionsEndingAlert),
                "alert.billing.autorefill_failed" => typeof(BillingAutorefillFailedAlert),
                "alert.billing.backup_card_charged" => typeof(BillingBackupCardChargedAlert),
                "alert.webhook.delivery_failing" => typeof(WebhookDeliveryFailingAlert),
                "alert.service.degraded" => typeof(ServiceDegradedAlert),
                "alert.service.recovered" => typeof(ServiceRecoveredAlert),
                "alert.test" => typeof(TestAlert),
                _ => throw new InvalidOperationException(webhookType),
            }, alert.GetType());

            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            Assert.Equal(root.GetProperty("alert_id").GetString(), alert.AlertId);
            Assert.Equal(root.GetProperty("created_at").GetInt64(), alert.CreatedAt);
            Assert.Equal(root.GetProperty("severity").GetString(), alert.Severity);
            Assert.Equal(root.GetProperty("title").GetString(), alert.Title);
            Assert.Equal(root.GetProperty("subtitle").GetString(), alert.Subtitle);
            Assert.Equal(root.GetProperty("url").GetString(), alert.Url);
            Assert.Equal("00000000-0000-4000-8000-000000000001", alert.Organization?.Id);
            Assert.Equal(string.Empty, alert.Organization?.Name);
            var data = root.GetProperty("data");
            Assert.Equal(data.GetProperty("event").GetString(), alert.Data?.Event);
            Assert.Equal(data.GetProperty("label").GetString(), alert.Data?.Label);
            Assert.Equal(data.GetProperty("value").GetString(), alert.Data?.Value);
            Assert.True(JsonElementEquals(root, alert.Payload));
        }

        [Fact]
        public void PublicOverloadsVerifyAgainstTheClock()
        {
            var body = AlertExamples.All["alert.billing.low_balance"];
            var bytes = Encoding.UTF8.GetBytes(body);
            var headers = AlertHeaders(body, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            var lookup = Lookup(headers);
            var secrets = new[] { OtherSecret, Secret };

            Assert.IsType<BillingLowBalanceAlert>(DiditWebhooks.VerifyAlert(bytes, headers, Secret));
            Assert.IsType<BillingLowBalanceAlert>(DiditWebhooks.VerifyAlert(bytes, headers, secrets));
            Assert.IsType<BillingLowBalanceAlert>(DiditWebhooks.VerifyAlert(bytes, lookup, Secret));
            Assert.IsType<BillingLowBalanceAlert>(DiditWebhooks.VerifyAlert(bytes, lookup, secrets, TimeSpan.FromSeconds(60)));
            Assert.IsType<BillingLowBalanceAlert>(DiditWebhooks.VerifyAlert(body, headers, Secret));
            Assert.IsType<BillingLowBalanceAlert>(DiditWebhooks.VerifyAlert(body, headers, secrets));
            Assert.IsType<BillingLowBalanceAlert>(DiditWebhooks.VerifyAlert(body, lookup, Secret));
            Assert.IsType<BillingLowBalanceAlert>(DiditWebhooks.VerifyAlert(body, lookup, secrets));
        }

        [Fact]
        public void AutorefillFailedReadsPaused()
        {
            var body = AlertExamples.All["alert.billing.autorefill_failed"];
            var alert = Assert.IsType<BillingAutorefillFailedAlert>(VerifyAlertAt(body, AlertHeaders(body)));

            Assert.True(alert.Paused);
            Assert.Equal(AlertSeverity.Critical, alert.Severity);
        }

        [Fact]
        public void ServiceDegradedReadsTheOpenIncident()
        {
            var body = AlertExamples.All["alert.service.degraded"];
            var alert = Assert.IsType<ServiceDegradedAlert>(VerifyAlertAt(body, AlertHeaders(body)));

            Assert.Equal("service_aml_screening", alert.Service);
            Assert.Equal("degraded", alert.Status);
            Assert.Equal("00000000-0000-4000-8000-000000000005", alert.IncidentId);
            Assert.Equal("AML screening", alert.ServiceName);
            Assert.Equal("degraded", alert.State);
            Assert.Equal(string.Empty, alert.Affected);
            Assert.Equal(string.Empty, alert.CountryName);
            Assert.Equal(new DateTimeOffset(2026, 11, 25, 8, 0, 0, TimeSpan.Zero), alert.StartedAt);
            Assert.Null(alert.ResolvedAt);
            Assert.Null(alert.DurationMinutes);
            Assert.Equal("AML screening is degraded.", alert.IncidentTitle);
            Assert.Equal("AML screening checks may be slow or fail since 08:00 UTC.", alert.IncidentBody);
            Assert.Equal("Service degraded", alert.Title);
        }

        [Fact]
        public void ServiceRecoveredReadsTheResolvedIncident()
        {
            var body = AlertExamples.All["alert.service.recovered"];
            var alert = Assert.IsType<ServiceRecoveredAlert>(VerifyAlertAt(body, AlertHeaders(body)));

            Assert.Equal("recovered", alert.Status);
            Assert.Equal(new DateTimeOffset(2026, 11, 25, 8, 15, 0, TimeSpan.Zero), alert.ResolvedAt);
            Assert.Equal(15, alert.DurationMinutes);
            Assert.Equal(AlertSeverity.Info, alert.Severity);
        }

        [Fact]
        public void ChangedBytesAreRejected()
        {
            var body = AlertExamples.All["alert.billing.low_balance"];
            var headers = AlertHeaders(body);

            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAlertAt(body.Replace("$12.00", "$13.00"), headers)));
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAlertAt(body + " ", headers)));
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAlertAt(body.Replace(",", ", "), headers)));
        }

        [Fact]
        public void ReserializedJsonIsRejected()
        {
            // The signature covers the raw bytes, not the JSON value: a re-encoded body does not verify.
            var body = AlertExamples.All["alert.test"];
            var headers = AlertHeaders(body);
            using var document = JsonDocument.Parse(body);
            var indented = JsonSerializer.Serialize(document.RootElement, Indented);

            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAlertAt(indented, headers)));
        }

        [Fact]
        public void TheTimestampIsSigned()
        {
            var body = AlertExamples.All["alert.test"];
            var headers = AlertHeaders(body);
            headers["X-Timestamp"] = Text(SignedAt + 1);

            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAlertAt(body, headers)));
        }

        [Fact]
        public void WrongSecretIsRejected()
        {
            var body = AlertExamples.All["alert.test"];

            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAlertAt(body, AlertHeaders(body, secret: OtherSecret))));
        }

        [Fact]
        public void TheKeyIsTheFullSecretIncludingItsPrefix()
        {
            var body = AlertExamples.All["alert.test"];
            var withoutPrefix = Secret.Substring("whsec_".Length);

            // Signed with the full secret, checked with the prefix stripped: rejected.
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAlertAt(body, AlertHeaders(body), secrets: new[] { withoutPrefix })));

            // Signed with the stripped secret, checked with the full secret: rejected.
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAlertAt(body, AlertHeaders(body, secret: withoutPrefix))));
        }

        [Fact]
        public void AcceptsAnyOfSeveralSecrets()
        {
            var body = AlertExamples.All["alert.test"];

            Assert.IsType<TestAlert>(VerifyAlertAt(body, AlertHeaders(body, secret: OtherSecret), secrets: new[] { Secret, OtherSecret }));
        }

        [Theory]
        [InlineData("CC7FFB2BF68C8282DCA23EE1BB26697A68A759FB851FC48E5E355659EC316F74")]
        [InlineData("cc7ffb2bf68c8282dca23ee1bb26697a68a759fb851fc48e5e355659ec316f7")]
        [InlineData("cc7ffb2bf68c8282dca23ee1bb26697a68a759fb851fc48e5e355659ec316f740")]
        [InlineData("zz7ffb2bf68c8282dca23ee1bb26697a68a759fb851fc48e5e355659ec316f74")]
        [InlineData("sha256=cc7ffb2bf68c8282dca23ee1bb26697a68a759fb851fc48e5e355659ec316f74")]
        [InlineData("   ")]
        public void MalformedSignatureIsInvalid(string signature)
        {
            var body = AlertExamples.All["alert.verification.in_review"];
            var headers = new Dictionary<string, string> { ["X-Timestamp"] = Text(SignedAt), ["X-Signature-V2"] = signature };

            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAlertAt(body, headers)));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void MissingSignatureIsReported(string? signature)
        {
            var body = AlertExamples.All["alert.test"];
            var headers = new Dictionary<string, string> { ["X-Timestamp"] = Text(SignedAt) };
            if (signature is not null)
            {
                headers["X-Signature-V2"] = signature;
            }

            Assert.Equal(WebhookVerificationReason.MissingSignature, Reason(() => VerifyAlertAt(body, headers)));
        }

        [Fact]
        public void OnlyXSignatureV2Counts()
        {
            var body = AlertExamples.All["alert.test"];
            var signature = AlertSignature(body, SignedAt);
            var headers = new Dictionary<string, string>
            {
                ["X-Timestamp"] = Text(SignedAt),
                ["X-Signature"] = signature,
                ["X-Signature-V2-Previous"] = signature,
            };

            Assert.Equal(WebhookVerificationReason.MissingSignature, Reason(() => VerifyAlertAt(body, headers)));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("-1795594502")]
        [InlineData("+1795594502")]
        [InlineData("1795594502.0")]
        [InlineData("1795594502e0")]
        [InlineData("99999999999999999999")]
        [InlineData("   ")]
        [InlineData("1795594502\n")]
        public void MissingOrMalformedTimestampIsReported(string? timestamp)
        {
            var body = AlertExamples.All["alert.test"];
            var headers = AlertHeaders(body);
            headers.Remove("X-Timestamp");
            if (timestamp is not null)
            {
                headers["X-Timestamp"] = timestamp;
            }

            Assert.Equal(WebhookVerificationReason.MissingTimestamp, Reason(() => VerifyAlertAt(body, headers)));
        }

        [Theory]
        [InlineData(-301)]
        [InlineData(301)]
        [InlineData(-86400)]
        public void TimestampOutsideFiveMinutesIsRejected(long offset)
        {
            var body = AlertExamples.All["alert.test"];

            Assert.Equal(
                WebhookVerificationReason.TimestampOutOfTolerance,
                Reason(() => VerifyAlertAt(body, AlertHeaders(body, SignedAt), now: SignedAt - offset)));
        }

        [Theory]
        [InlineData(-300)]
        [InlineData(0)]
        [InlineData(300)]
        public void TimestampWithinFiveMinutesIsAccepted(long offset)
        {
            var body = AlertExamples.All["alert.test"];

            Assert.IsType<TestAlert>(VerifyAlertAt(body, AlertHeaders(body, SignedAt), now: SignedAt - offset));
        }

        [Fact]
        public void CustomToleranceApplies()
        {
            var body = AlertExamples.All["alert.test"];

            Assert.Equal(
                WebhookVerificationReason.TimestampOutOfTolerance,
                Reason(() => VerifyAlertAt(body, AlertHeaders(body), tolerance: TimeSpan.FromSeconds(5))));
            Assert.IsType<TestAlert>(VerifyAlertAt(body, AlertHeaders(body), now: SignedAt + 600, tolerance: TimeSpan.FromMinutes(15)));
        }

        [Fact]
        public void TimestampIsCheckedBeforeTheSignatureAndTheBody()
        {
            const string NotJson = "not json";

            // Stale, unsigned and unparseable: the timestamp fails first.
            Assert.Equal(
                WebhookVerificationReason.TimestampOutOfTolerance,
                Reason(() => VerifyAlertAt(NotJson, new Dictionary<string, string> { ["X-Timestamp"] = Text(SignedAt - 3600) })));

            // Fresh but badly signed and unparseable: the signature fails before parsing.
            Assert.Equal(
                WebhookVerificationReason.InvalidSignature,
                Reason(() => VerifyAlertAt(NotJson, AlertHeaders(AlertExamples.All["alert.test"]))));
        }

        [Theory]
        [InlineData("not json")]
        [InlineData("[1,2,3]")]
        [InlineData("\"alert\"")]
        [InlineData("")]
        public void SignedBodyThatIsNotAJsonObjectIsInvalidPayload(string body)
        {
            Assert.Equal(WebhookVerificationReason.InvalidPayload, Reason(() => VerifyAlertAt(body, AlertHeaders(body))));
        }

        [Fact]
        public void UnknownAlertTypeIsKeptWithItsEnvelope()
        {
            const string Body = "{\"alert_id\":\"alt_00000000000000ff\",\"created_at\":1795594500,\"data\":{\"event\":\"new_thing\",\"label\":\"Item\",\"value\":\"#7\",\"extra\":{\"n\":1}},"
                + "\"future_field\":true,\"organization\":{\"id\":\"00000000-0000-4000-8000-000000000001\",\"name\":\"Example\"},\"severity\":\"warning\","
                + "\"subtitle\":\"\",\"title\":\"Something new\",\"url\":\"https://business.didit.me/console\",\"webhook_type\":\"alert.something.new\"}";

            var alert = Assert.IsType<UnknownAlert>(VerifyAlertAt(Body, AlertHeaders(Body)));

            Assert.Equal("alert.something.new", alert.WebhookType);
            Assert.Equal("alt_00000000000000ff", alert.AlertId);
            Assert.Equal("Example", alert.Organization?.Name);
            Assert.Equal("new_thing", alert.Data?.Event);
            Assert.Equal(1, alert.Data!.Payload.GetProperty("extra").GetProperty("n").GetInt32());
            Assert.True(alert.Payload.GetProperty("future_field").GetBoolean());
        }

        [Fact]
        public void UnknownDataKeysOnAKnownTypeAreKept()
        {
            var body = AlertExamples.All["alert.billing.autorefill_failed"].Replace("\"paused\":true", "\"attempts\":3,\"paused\":false");

            var alert = Assert.IsType<BillingAutorefillFailedAlert>(VerifyAlertAt(body, AlertHeaders(body)));

            Assert.False(alert.Paused);
            Assert.Equal(3, alert.Data!.Payload.GetProperty("attempts").GetInt32());
        }

        [Fact]
        public void FieldsOfAnUnexpectedTypeReadAsNull()
        {
            const string Body = "{\"alert_id\":7,\"created_at\":\"soon\",\"data\":{\"event\":1,\"paused\":\"yes\"},\"organization\":\"acme\",\"webhook_type\":\"alert.billing.autorefill_failed\"}";

            var alert = Assert.IsType<BillingAutorefillFailedAlert>(VerifyAlertAt(Body, AlertHeaders(Body)));

            Assert.Null(alert.AlertId);
            Assert.Null(alert.CreatedAt);
            Assert.Null(alert.Organization);
            Assert.Null(alert.Data?.Event);
            Assert.Null(alert.Paused);
            Assert.Null(alert.Title);
        }

        [Theory]
        [InlineData("{\"data\":\"x\"}")]
        [InlineData("{\"webhook_type\":null}")]
        [InlineData("{\"webhook_type\":7}")]
        public void BodyWithoutAStringWebhookTypeIsInvalidPayload(string body)
        {
            Assert.Equal(WebhookVerificationReason.InvalidPayload, Reason(() => VerifyAlertAt(body, AlertHeaders(body))));
        }

        [Fact]
        public void PaddedTimestampIsRejectedEvenWhenTheTrimmedValueIsSigned()
        {
            var body = AlertExamples.All["alert.test"];
            foreach (var padded in new[] { " " + Text(SignedAt), Text(SignedAt) + " ", "\t" + Text(SignedAt) })
            {
                var headers = AlertHeaders(body);
                headers["X-Timestamp"] = padded;

                Assert.Equal(WebhookVerificationReason.MissingTimestamp, Reason(() => VerifyAlertAt(body, headers)));
                Assert.Equal(WebhookVerificationReason.MissingTimestamp, Reason(() => DiditWebhooks.VerifyAlert(body, headers, Secret, TimeSpan.FromDays(36500))));
            }
        }

        [Fact]
        public void PaddedSignatureIsRejectedEvenWhenTheTrimmedValueMatches()
        {
            var body = AlertExamples.All["alert.test"];
            var signature = AlertSignature(body, SignedAt);
            foreach (var padded in new[] { " " + signature, signature + " ", signature + "\r\n" })
            {
                var headers = AlertHeaders(body);
                headers["X-Signature-V2"] = padded;

                Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAlertAt(body, headers)));
                Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => DiditWebhooks.VerifyAlert(body, headers, Secret, TimeSpan.FromDays(36500))));
            }
        }

        [Fact]
        public void NonAsciiBodiesAreSignedAsRawBytes()
        {
            const string Body = "{\"organization\":{\"id\":\"00000000-0000-4000-8000-000000000001\",\"name\":\"Café ☃\"},\"webhook_type\":\"alert.test\"}";

            var alert = VerifyAlertAt(Body, AlertHeaders(Body));

            Assert.Equal("Café ☃", alert.Organization?.Name);
        }

        [Fact]
        public void HeaderNamesAreCaseInsensitive()
        {
            var body = AlertExamples.All["alert.test"];
            var signed = AlertHeaders(body);
            var lowercase = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["x-timestamp"] = signed["X-Timestamp"],
                ["x-signature-v2"] = signed["X-Signature-V2"],
            };

            Assert.IsType<TestAlert>(VerifyAlertAt(body, lowercase));

            // A case-sensitive adapter that only knows the lowercase spelling.
            Func<string, string?> caseSensitive = name => lowercase.TryGetValue(name, out var value) ? value : null;
            Assert.IsType<TestAlert>(DiditWebhooks.VerifyAlertCore(Encoding.UTF8.GetBytes(body), caseSensitive, new[] { Secret }, Tolerance, DateTimeOffset.FromUnixTimeSeconds(VerifiedAt)));
        }

        [Fact]
        public void AVerificationWebhookDoesNotVerifyAsAnAlert()
        {
            var body = SessionBody();
            var headers = SignedHeaders(body);

            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => DiditWebhooks.VerifyAlertCore(
                Encoding.UTF8.GetBytes(body), Lookup(headers), new[] { Secret }, Tolerance, DateTimeOffset.FromUnixTimeSeconds(Now))));
        }

        [Fact]
        public void AnAlertDoesNotVerifyAsAVerificationWebhook()
        {
            var body = AlertExamples.All["alert.test"];

            Assert.Equal(WebhookVerificationReason.MissingTimestamp, Reason(() => VerifyAt(body, AlertHeaders(body), now: VerifiedAt)));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        public void EmptySecretIsAConfigurationError(string? secret)
        {
            var body = AlertExamples.All["alert.test"];
            var headers = AlertHeaders(body);

            Assert.Throws<ConfigurationException>(() => DiditWebhooks.VerifyAlert(body, headers, secret!));
            Assert.Throws<ConfigurationException>(() => DiditWebhooks.VerifyAlert(Encoding.UTF8.GetBytes(body), Lookup(headers), secret!));
            Assert.Throws<ConfigurationException>(() => DiditWebhooks.VerifyAlert(body, headers, new[] { Secret, secret! }));
            Assert.Throws<ConfigurationException>(() => DiditWebhooks.VerifyAlert(body, headers, Array.Empty<string>()));
            Assert.Throws<ConfigurationException>(() => DiditWebhooks.VerifyAlert(body, headers, (IEnumerable<string>)null!));
        }

        [Fact]
        public void ConfigurationErrorComesBeforeAnythingElse()
        {
            Assert.Throws<ConfigurationException>(() => DiditWebhooks.VerifyAlert("not json", new Dictionary<string, string>(), string.Empty));
            Assert.Throws<ConfigurationException>(() => DiditWebhooks.VerifyAlert((byte[])null!, (Func<string, string?>)null!, string.Empty));
        }

        [Fact]
        public void NullArgumentsThrow()
        {
            var headers = new Dictionary<string, string>();

            Assert.Throws<ArgumentNullException>(() => DiditWebhooks.VerifyAlert((string)null!, headers, Secret));
            Assert.Throws<ArgumentNullException>(() => DiditWebhooks.VerifyAlert((byte[])null!, headers, Secret));
            Assert.Throws<ArgumentNullException>(() => DiditWebhooks.VerifyAlert("{}", (IEnumerable<KeyValuePair<string, string>>)null!, Secret));
            Assert.Throws<ArgumentNullException>(() => DiditWebhooks.VerifyAlert("{}", (Func<string, string?>)null!, Secret));
        }

        [Fact]
        public void NegativeToleranceIsAConfigurationError()
        {
            var body = AlertExamples.All["alert.test"];

            Assert.Throws<ConfigurationException>(() => VerifyAlertAt(body, AlertHeaders(body), tolerance: TimeSpan.FromSeconds(-1)));
            Assert.Throws<ConfigurationException>(() => DiditWebhooks.VerifyAlert(body, new Dictionary<string, string>(), Secret, TimeSpan.FromSeconds(-1)));
        }

        [Theory]
        [InlineData("{\"webhook_type\":\"alert.te\u0000st\"}")]
        [InlineData("{\"webhook_type\":\"alert.test\",\"data\":{\"label\":\"x\u0000\"}}")]
        [InlineData("\u0000")]
        public void SignedBodyWithInvalidUtf8IsInvalidPayload(string template)
        {
            var bytes = Encoding.UTF8.GetBytes(template.Replace("\u0000", "\u0001"));
            for (var i = 0; i < bytes.Length; i++)
            {
                if (bytes[i] == 0x01)
                {
                    bytes[i] = 0xFF;
                }
            }

            var prefix = Encoding.ASCII.GetBytes(Text(SignedAt) + ".");
            using var hmac = new System.Security.Cryptography.HMACSHA256(Encoding.UTF8.GetBytes(Secret));
            var signature = string.Concat(hmac.ComputeHash(prefix.Concat(bytes).ToArray()).Select(b => b.ToString("x2", CultureInfo.InvariantCulture)));
            var headers = new Dictionary<string, string> { ["X-Timestamp"] = Text(SignedAt), ["X-Signature-V2"] = signature };

            var error = Assert.Throws<WebhookVerificationException>(() => DiditWebhooks.VerifyAlertCore(
                bytes, Lookup(headers), new[] { Secret }, Tolerance, DateTimeOffset.FromUnixTimeSeconds(VerifiedAt)));
            Assert.Equal(WebhookVerificationReason.InvalidPayload, error.Reason);
        }

        private static string AlertSignature(string body, long timestamp, string secret = Secret) => Hmac(secret, Text(timestamp) + "." + body);

        private static Dictionary<string, string> AlertHeaders(string body, long timestamp = SignedAt, string secret = Secret) =>
            new()
            {
                ["Content-Type"] = "application/json",
                ["User-Agent"] = "Didit-Alerts/1.0",
                ["X-Timestamp"] = Text(timestamp),
                ["X-Signature-V2"] = AlertSignature(body, timestamp, secret),
            };

        private static DiditAlert VerifyAlertAt(
            string body,
            IReadOnlyDictionary<string, string> headers,
            long now = VerifiedAt,
            IReadOnlyList<string>? secrets = null,
            TimeSpan? tolerance = null) =>
            DiditWebhooks.VerifyAlertCore(
                Encoding.UTF8.GetBytes(body),
                Lookup(headers),
                secrets ?? new[] { Secret },
                tolerance ?? Tolerance,
                DateTimeOffset.FromUnixTimeSeconds(now));

        private static JsonElement Parse(string json)
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.Clone();
        }

        private static bool JsonElementEquals(JsonElement left, JsonElement right) =>
            DiditWebhooks.Canonicalize(left) == DiditWebhooks.Canonicalize(right);
    }

    /// <summary>
    /// The published alert examples (<c>alert-webhook-examples.json</c>), keyed by <c>webhook_type</c>, each as the exact
    /// body Didit sends: compact JSON with sorted keys.
    /// </summary>
    internal static class AlertExamples
    {
        private static readonly Lazy<IReadOnlyDictionary<string, string>> Loaded = new(Load);

        public static IReadOnlyDictionary<string, string> All => Loaded.Value;

        private static IReadOnlyDictionary<string, string> Load()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "fixtures", "alert-webhook-examples.json");
            using var document = JsonDocument.Parse(File.ReadAllText(path));
            var examples = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var item in document.RootElement.GetProperty("examples").EnumerateArray())
            {
                examples.Add(item.GetProperty("webhook_type").GetString()!, item.GetProperty("body").GetString()!);
            }

            return examples;
        }
    }
}
