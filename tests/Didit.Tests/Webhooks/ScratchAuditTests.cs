using System;
using System.Collections.Generic;
using Xunit;
using static Didit.Tests.Webhooks.WebhookTestSupport;

namespace Didit.Tests.Webhooks
{
    public sealed class ScratchAuditTests
    {
        private const string Env = "\"application_id\":\"app-1\",\"environment\":\"sandbox\",\"event_id\":\"evt-1\",\"timestamp\":1760702400";

        private static string B(string type, string fields) => "{" + Env + ",\"webhook_type\":\"" + type + "\"," + fields + "}";

        [Fact]
        public void S1_CanonicalUnderflowIsRejected_RawReadsNull()
        {
            var signedBody = B("wallet.alert.triggered", "\"risk_score\":0");
            var changed = B("wallet.alert.triggered", "\"risk_score\":1e-400");
            var headers = SignedHeaders(signedBody);
            Assert.Equal(DiditWebhooks.Canonicalize(signedBody), DiditWebhooks.Canonicalize(changed));
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyParsedAt(changed, headers)));
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAt(changed, headers)));
            var raw = Assert.IsType<WalletAlertTriggeredEvent>(SignAndVerify(changed));
            Assert.Null(raw.RiskScore);
        }

        [Fact]
        public void S3_CanonicalFractionReadsNullWithoutThrowing()
        {
            var signedBody = B("wallet.alert.triggered", "\"risk_score\":92.5");
            var changed = B("wallet.alert.triggered", "\"risk_score\":9.25e1");
            var e = Assert.IsType<WalletAlertTriggeredEvent>(VerifyParsedAt(changed, SignedHeaders(signedBody)));
            Assert.Equal(WebhookSignature.Canonical, e.VerifiedBy);
            Assert.Null(e.RiskScore);
        }

        [Fact]
        public void S5_DoubleReprOfLargeWholeNumberIsRejectedUnderCanonical()
        {
            var signedBody = B("status.updated", "\"session_id\":\"s\",\"status\":\"Approved\",\"workflow_version\":1152921504606846976");
            var changed = B("status.updated", "\"session_id\":\"s\",\"status\":\"Approved\",\"workflow_version\":1.152921504606847e+18");
            var headers = SignedHeaders(signedBody);
            Assert.Equal(DiditWebhooks.Canonicalize(signedBody), DiditWebhooks.Canonicalize(changed));
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyParsedAt(changed, headers)));
        }

        [Fact]
        public void S7_SimpleFallbackWhenCanonicalAmbiguous()
        {
            var signedBody = B("wallet.alert.triggered", "\"risk_score\":92");
            var changed = B("wallet.alert.triggered", "\"risk_score\":92.000000000000001");
            var headers = SignedHeaders(signedBody);
            // all three headers, allowSimple: canonical matches first, so it throws instead of falling back
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAt(changed, headers, allowSimple: true)));
            var onlySimple = new Dictionary<string, string> { ["X-Signature-Simple"] = headers["X-Signature-Simple"], ["X-Timestamp"] = headers["X-Timestamp"] };
            var e = VerifyAt(changed, onlySimple, allowSimple: true);
            Assert.False(e.IsBodyAuthenticated);
        }

        [Fact]
        public void S8_CanonicalDecimalCreatedAtAndCounts()
        {
            var signedBody = "{\"application_id\":\"app-1\",\"created_at\":1760702390,\"event_id\":\"evt-1\",\"timestamp\":1760702400,\"webhook_type\":\"bank.data.updated\",\"accounts\":[{\"account_id\":\"a\",\"added\":3,\"modified\":0,\"removed\":1}]}";
            var changed = signedBody.Replace("1760702390", "1760702390.0").Replace("\"added\":3", "\"added\":3.0").Replace("\"modified\":0", "\"modified\":0.0").Replace("\"removed\":1", "\"removed\":1e0");
            var e = Assert.IsType<BankDataUpdatedEvent>(VerifyParsedAt(changed, SignedHeaders(signedBody)));
            Assert.Equal(1760702390, e.CreatedAt);
            Assert.Equal(3, e.Accounts![0].Added);
            Assert.Equal(0, e.Accounts![0].Modified);
            Assert.Equal(1, e.Accounts![0].Removed);
        }

        [Fact]
        public void S9_BaseBehaviourProbe_DecimalTimestampStillMissingTimestamp()
        {
            var body = "{\"event_id\":\"evt-1\",\"timestamp\":1760702400.0,\"webhook_type\":\"wallet.alert.triggered\",\"risk_score\":92}";
            var headers = new Dictionary<string, string> { ["X-Signature"] = Hmac(Secret, body) };
            Assert.Equal(WebhookVerificationReason.MissingTimestamp, Reason(() => VerifyAt(body, headers)));
        }
    }
}
