using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using Didit.Internal;
using Xunit;

namespace Didit.Tests.Core
{
    /// <summary>Executable assertions for the mechanically checkable rules in docs/DESIGN.md.</summary>
    public sealed class DesignContractTests
    {
        [Fact]
        public void Error_hierarchy_matches_design_section_7()
        {
            Assert.True(typeof(Exception).IsAssignableFrom(typeof(DiditException)));
            Assert.Equal(typeof(DiditException), typeof(ConfigurationException).BaseType);
            Assert.Equal(typeof(DiditException), typeof(ApiConnectionException).BaseType);
            Assert.Equal(typeof(ApiConnectionException), typeof(ApiTimeoutException).BaseType);
            Assert.Equal(typeof(DiditException), typeof(ApiStatusException).BaseType);
            Assert.Equal(typeof(DiditException), typeof(WebhookVerificationException).BaseType);

            var statusSubclasses = new[]
            {
                typeof(BadRequestException),
                typeof(AuthenticationException),
                typeof(PermissionDeniedException),
                typeof(NotFoundException),
                typeof(ConflictException),
                typeof(UnprocessableEntityException),
                typeof(RateLimitException),
                typeof(InternalServerException),
            };
            foreach (var type in statusSubclasses)
            {
                Assert.Equal(typeof(ApiStatusException), type.BaseType);
            }
        }

        [Fact]
        public void Client_defaults_and_user_agent_format_match_design_section_6()
        {
            var options = new DiditClientOptions();
            Assert.Equal(new Uri("https://verification.didit.me"), options.BaseUrl);
            Assert.Equal(new Uri("https://apx.didit.me/auth/v2"), options.AccountBaseUrl);
            Assert.Equal(TimeSpan.FromSeconds(60), options.Timeout);
            Assert.Equal(2, options.MaxRetries);

            Assert.Matches(new Regex(@"^dotnet/\d+\.\d+\.\d+"), UserAgent.ClientHeader);
            Assert.Matches(new Regex(@"^didit-dotnet/\d+\.\d+\.\d+\S* \([^;()]+; [^;()]+\)$"), UserAgent.Value);
        }

        [Fact]
        public void Webhook_header_constants_reasons_and_event_types_match_design_section_9()
        {
            Assert.Equal(TimeSpan.FromSeconds(300), DiditWebhooks.DefaultTolerance);
            Assert.Equal("X-Signature", DiditWebhooks.SignatureHeader);
            Assert.Equal("X-Signature-V2", DiditWebhooks.SignatureV2Header);
            Assert.Equal("X-Signature-Simple", DiditWebhooks.SignatureSimpleHeader);
            Assert.Equal("X-Signature-Previous", DiditWebhooks.SignaturePreviousHeader);
            Assert.Equal("X-Signature-V2-Previous", DiditWebhooks.SignatureV2PreviousHeader);
            Assert.Equal("X-Signature-Simple-Previous", DiditWebhooks.SignatureSimplePreviousHeader);
            Assert.Equal("X-Timestamp", DiditWebhooks.TimestampHeader);

            Assert.Equal("missing_signature", WebhookVerificationReason.MissingSignature);
            Assert.Equal("invalid_signature", WebhookVerificationReason.InvalidSignature);
            Assert.Equal("timestamp_mismatch", WebhookVerificationReason.TimestampMismatch);
            Assert.Equal("timestamp_out_of_tolerance", WebhookVerificationReason.TimestampOutOfTolerance);
            Assert.Equal("missing_timestamp", WebhookVerificationReason.MissingTimestamp);
            Assert.Equal("invalid_payload", WebhookVerificationReason.InvalidPayload);

            var expectedTypes = new Dictionary<string, Type>
            {
                ["status.updated"] = typeof(SessionStatusUpdatedEvent),
                ["data.updated"] = typeof(SessionDataUpdatedEvent),
                ["user.status.updated"] = typeof(UserStatusUpdatedEvent),
                ["user.data.updated"] = typeof(UserDataUpdatedEvent),
                ["business.status.updated"] = typeof(BusinessStatusUpdatedEvent),
                ["business.data.updated"] = typeof(BusinessDataUpdatedEvent),
                ["activity.created"] = typeof(ActivityCreatedEvent),
                ["transaction.created"] = typeof(TransactionCreatedEvent),
                ["transaction.status.updated"] = typeof(TransactionStatusUpdatedEvent),
                ["travel_rule.status.updated"] = typeof(TravelRuleStatusUpdatedEvent),
                ["wallet.alert.triggered"] = typeof(WalletAlertTriggeredEvent),
                ["workflow.compliance_changed"] = typeof(WorkflowComplianceChangedEvent),
                ["kyb.registry_search.resolved"] = typeof(KybRegistrySearchResolvedEvent),
                ["bank.link.completed"] = typeof(BankLinkCompletedEvent),
                ["bank.link.cancelled"] = typeof(BankLinkCancelledEvent),
                ["bank.link.expired"] = typeof(BankLinkExpiredEvent),
                ["bank.link.failed"] = typeof(BankLinkFailedEvent),
                ["bank.connection.created"] = typeof(BankConnectionCreatedEvent),
                ["bank.connection.updated"] = typeof(BankConnectionUpdatedEvent),
                ["bank.connection.consent_expiring"] = typeof(BankConnectionConsentExpiringEvent),
                ["bank.connection.renewal_required"] = typeof(BankConnectionRenewalRequiredEvent),
                ["bank.connection.renewed"] = typeof(BankConnectionRenewedEvent),
                ["bank.connection.revoked"] = typeof(BankConnectionRevokedEvent),
                ["bank.connection.deleted"] = typeof(BankConnectionDeletedEvent),
                ["bank.connection.history_complete"] = typeof(BankConnectionHistoryCompleteEvent),
                ["bank.data.updated"] = typeof(BankDataUpdatedEvent),
                ["bank.sync.completed"] = typeof(BankSyncCompletedEvent),
                ["bank.sync.failed"] = typeof(BankSyncFailedEvent),
                ["bank.sync.recovered"] = typeof(BankSyncRecoveredEvent),
            };

            foreach (var entry in expectedTypes)
            {
                using var doc = JsonDocument.Parse("{\"webhook_type\":\"" + entry.Key + "\",\"timestamp\":1760702400}");
                var parsed = WebhookEventFactory.Create(doc.RootElement.Clone(), WebhookSignature.RawBody);
                Assert.IsType(entry.Value, parsed);
            }

            using var unknownDoc = JsonDocument.Parse("{\"webhook_type\":\"future.event.v99\",\"timestamp\":1760702400}");
            Assert.IsType<UnknownEvent>(WebhookEventFactory.Create(unknownDoc.RootElement.Clone(), WebhookSignature.RawBody));
        }
    }
}
