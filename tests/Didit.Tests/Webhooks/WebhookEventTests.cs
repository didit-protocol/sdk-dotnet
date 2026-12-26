using System;
using System.Text.Json;
using Xunit;
using static Didit.Tests.Webhooks.WebhookTestSupport;

namespace Didit.Tests.Webhooks
{
    /// <summary>The typed events of DESIGN.md 9.4, with payloads shaped like the backend builds them.</summary>
    public sealed class WebhookEventTests
    {
        private static readonly string Envelope =
            "\"application_id\":\"app-1\",\"created_at\":1760702390,\"environment\":\"sandbox\",\"event_id\":\"evt-1\",\"timestamp\":" + Text(Timestamp);

        [Fact]
        public void SessionStatusUpdatedMapsEveryField()
        {
            var verified = SignAndVerify(Body(
                "status.updated",
                "\"session_id\":\"s-1\",\"status\":\"Approved\",\"workflow_id\":\"wf-1\",\"workflow_version\":3,\"vendor_data\":\"user-42\","
                + "\"metadata\":{\"plan\":\"pro\"},\"trigger\":\"manual_review\",\"sandbox_scenario\":null,"
                + "\"decision\":{\"session_id\":\"s-1\",\"status\":\"Approved\",\"id_verifications\":[]}"));

            var session = Assert.IsType<SessionStatusUpdatedEvent>(verified);
            Assert.Equal("evt-1", session.EventId);
            Assert.Equal("status.updated", session.WebhookType);
            Assert.Equal(Timestamp, session.Timestamp);
            Assert.Equal(1760702390, session.CreatedAt);
            Assert.Equal("app-1", session.ApplicationId);
            Assert.Equal(WebhookEnvironment.Sandbox, session.Environment);
            Assert.Equal("s-1", session.SessionId);
            Assert.Null(session.BusinessSessionId);
            Assert.Null(session.SessionKind);
            Assert.Equal("Approved", session.Status);
            Assert.Equal("wf-1", session.WorkflowId);
            Assert.Equal(3, session.WorkflowVersion);
            Assert.Equal("user-42", session.VendorData);
            Assert.Equal("pro", session.Metadata!.Value.GetProperty("plan").GetString());
            Assert.NotNull(session.Decision);
            Assert.Null(session.ResubmitInfo);
            Assert.Equal("manual_review", session.Payload.GetProperty("trigger").GetString());
            Assert.True(session.IsBodyAuthenticated);
        }

        [Fact]
        public void SessionDataUpdatedCarriesResubmitInfo()
        {
            var verified = SignAndVerify(Body(
                "data.updated",
                "\"session_id\":\"s-2\",\"status\":\"Resubmitted\",\"resubmit_info\":{\"nodes_to_resubmit\":[],\"reasons\":{}}"));

            var session = Assert.IsType<SessionDataUpdatedEvent>(verified);
            Assert.Equal("Resubmitted", session.Status);
            Assert.Equal(JsonValueKind.Object, session.ResubmitInfo!.Value.ValueKind);
            Assert.Null(session.Decision);
        }

        [Fact]
        public void BusinessSessionEventsAreSessionEvents()
        {
            var verified = SignAndVerify(Body(
                "status.updated",
                "\"session_id\":\"b-1\",\"business_session_id\":\"b-1\",\"session_kind\":\"business\",\"status\":\"In Review\","
                + "\"vendor_business_id\":\"vb-1\",\"decision\":{\"session_id\":\"b-1\",\"session_kind\":\"business\",\"registry_checks\":[]}"));

            var session = Assert.IsType<SessionStatusUpdatedEvent>(verified);
            Assert.Equal("b-1", session.BusinessSessionId);
            Assert.Equal("business", session.SessionKind);
            Assert.NotNull(session.Decision);
        }

        [Fact]
        public void UnreadableDecisionIsNull()
        {
            var notAnObject = SignAndVerify(Body("status.updated", "\"session_id\":\"s-1\",\"decision\":\"pending\""));
            var wrongShape = SignAndVerify(Body("status.updated", "\"session_id\":\"s-1\",\"decision\":{\"status\":{\"nested\":true}}"));

            Assert.Null(Assert.IsType<SessionStatusUpdatedEvent>(notAnObject).Decision);
            Assert.Null(Assert.IsType<SessionStatusUpdatedEvent>(wrongShape).Decision);
            Assert.Equal(JsonValueKind.Object, wrongShape.Payload.GetProperty("decision").ValueKind);
        }

        [Fact]
        public void UserEventsMapTheirFields()
        {
            var status = SignAndVerify(Body(
                "user.status.updated",
                "\"vendor_user_id\":\"vu-1\",\"vendor_data\":\"customer-1\",\"status\":\"Approved\",\"previous_status\":\"In Review\""));
            var data = SignAndVerify(Body(
                "user.data.updated",
                "\"vendor_user_id\":\"vu-1\",\"vendor_data\":null,\"status\":\"Approved\",\"changed_fields\":[\"full_name\"],\"changes\":{}"));

            var statusEvent = Assert.IsType<UserStatusUpdatedEvent>(status);
            Assert.Equal("vu-1", statusEvent.VendorUserId);
            Assert.Equal("customer-1", statusEvent.VendorData);
            Assert.Equal("Approved", statusEvent.Status);
            var dataEvent = Assert.IsType<UserDataUpdatedEvent>(data);
            Assert.Null(dataEvent.VendorData);
            Assert.Equal("full_name", dataEvent.Payload.GetProperty("changed_fields")[0].GetString());
        }

        [Fact]
        public void BusinessEventsMapTheirFields()
        {
            var status = SignAndVerify(Body(
                "business.status.updated",
                "\"vendor_business_id\":\"vb-1\",\"vendor_data\":\"company-1\",\"status\":\"Declined\""));
            var data = SignAndVerify(Body("business.data.updated", "\"vendor_business_id\":\"vb-1\",\"status\":\"Approved\""));

            var statusEvent = Assert.IsType<BusinessStatusUpdatedEvent>(status);
            Assert.Equal("vb-1", statusEvent.VendorBusinessId);
            Assert.Equal("company-1", statusEvent.VendorData);
            Assert.Equal("Declined", statusEvent.Status);
            Assert.Equal("vb-1", Assert.IsType<BusinessDataUpdatedEvent>(data).VendorBusinessId);
        }

        [Fact]
        public void TransactionEventsMapTheirFields()
        {
            var created = SignAndVerify(Body(
                "transaction.created",
                "\"transaction_id\":\"t-1\",\"txn_id\":\"txn_1\",\"status\":\"AWAITING_USER\",\"score\":75,\"severity\":\"high\","
                + "\"amount\":\"1500.000000000000000000\",\"currency\":\"USD\",\"direction\":\"inbound\","
                + "\"action_required\":{\"type\":\"wallet_ownership\",\"url\":\"https://example.com/w\"}"));
            var updated = SignAndVerify(Body(
                "transaction.status.updated",
                "\"transaction_id\":\"t-1\",\"amount\":1500.5,\"score\":12.5,\"action_required\":null"));

            var createdEvent = Assert.IsType<TransactionCreatedEvent>(created);
            Assert.Equal("t-1", createdEvent.TransactionId);
            Assert.Equal("txn_1", createdEvent.TxnId);
            Assert.Equal("AWAITING_USER", createdEvent.Status);
            Assert.Equal(75, createdEvent.Score);
            Assert.Equal("high", createdEvent.Severity);
            Assert.Equal("1500.000000000000000000", createdEvent.Amount);
            Assert.Equal("USD", createdEvent.Currency);
            Assert.Equal("inbound", createdEvent.Direction);
            Assert.Equal("wallet_ownership", createdEvent.ActionRequired!.Value.GetProperty("type").GetString());
            var updatedEvent = Assert.IsType<TransactionStatusUpdatedEvent>(updated);
            Assert.Equal("1500.5", updatedEvent.Amount);
            Assert.Equal(12.5, updatedEvent.Score);
            Assert.Null(updatedEvent.ActionRequired);
        }

        [Fact]
        public void TravelRuleStatusUpdatedMapsItsFields()
        {
            var verified = SignAndVerify(Body(
                "travel_rule.status.updated",
                "\"transaction_id\":\"t-2\",\"txn_id\":\"txn_2\",\"travel_rule_status\":\"COMPLETED\",\"rail\":\"\",\"direction\":\"outbound\""));

            var travelRule = Assert.IsType<TravelRuleStatusUpdatedEvent>(verified);
            Assert.Equal("t-2", travelRule.TransactionId);
            Assert.Equal("txn_2", travelRule.TxnId);
            Assert.Equal("COMPLETED", travelRule.TravelRuleStatus);
            Assert.Equal(string.Empty, travelRule.Rail);
            Assert.Equal("outbound", travelRule.Direction);
        }

        private const string WalletAlertFields =
            "\"alert_id\":\"aaaaaaaa-0000-4000-8000-000000000001\",\"alert_event\":\"opened\",\"alert_status\":\"OPEN\","
            + "\"alert_code\":\"SANCTIONS_EXPOSURE\",\"alert_title\":\"Sanctions exposure\",\"risk_score\":92,\"severity\":\"CRITICAL\","
            + "\"sanctions_hit\":true,\"triggered_at\":\"2026-12-03T09:00:00.123456+00:00\","
            + "\"screened_address_id\":\"bbbbbbbb-0000-4000-8000-000000000001\","
            + "\"wallet_address\":\"0x1111111111111111111111111111111111111111\",\"blockchain\":\"BASE\","
            + "\"dominant_risk_category\":\"sanctions\",\"ongoing_monitoring\":true,\"screening_source\":\"TRANSACTION\","
            + "\"transaction_id\":\"cccccccc-0000-4000-8000-000000000001\"";

        [Fact]
        public void WalletAlertTriggeredMapsEveryField()
        {
            var verified = SignAndVerify(Body("wallet.alert.triggered", WalletAlertFields));

            var alert = Assert.IsType<WalletAlertTriggeredEvent>(verified);
            Assert.Equal("wallet.alert.triggered", alert.WebhookType);
            Assert.Equal("evt-1", alert.EventId);
            Assert.True(alert.IsBodyAuthenticated);
            Assert.Equal("aaaaaaaa-0000-4000-8000-000000000001", alert.AlertId);
            Assert.Equal("opened", alert.AlertEvent);
            Assert.Equal("OPEN", alert.AlertStatus);
            Assert.Equal("SANCTIONS_EXPOSURE", alert.AlertCode);
            Assert.Equal("Sanctions exposure", alert.AlertTitle);
            Assert.Equal(92L, alert.RiskScore);
            Assert.Equal("CRITICAL", alert.Severity);
            Assert.True(alert.SanctionsHit);
            Assert.Equal(new DateTimeOffset(2026, 12, 3, 9, 0, 0, TimeSpan.Zero).AddTicks(1234560), alert.TriggeredAt);
            Assert.Equal("bbbbbbbb-0000-4000-8000-000000000001", alert.ScreenedAddressId);
            Assert.Equal("0x1111111111111111111111111111111111111111", alert.WalletAddress);
            Assert.Equal("BASE", alert.Blockchain);
            Assert.Equal("sanctions", alert.DominantRiskCategory);
            Assert.True(alert.OngoingMonitoring);
            Assert.Equal("TRANSACTION", alert.ScreeningSource);
            Assert.Equal("cccccccc-0000-4000-8000-000000000001", alert.TransactionId);
        }

        [Fact]
        public void WalletAlertTriggeredKeepsNullsAndValuesThisVersionDoesNotKnow()
        {
            var fields = WalletAlertFields
                .Replace("\"alert_event\":\"opened\"", "\"alert_event\":\"some_future_event\"")
                .Replace("\"alert_status\":\"OPEN\"", "\"alert_status\":\"SOME_FUTURE_STATUS\"")
                .Replace("\"alert_code\":\"SANCTIONS_EXPOSURE\"", "\"alert_code\":\"SOME_FUTURE_CODE\"")
                .Replace("\"severity\":\"CRITICAL\"", "\"severity\":\"SOME_FUTURE_SEVERITY\"")
                .Replace("\"screening_source\":\"TRANSACTION\"", "\"screening_source\":\"SOME_FUTURE_SOURCE\"")
                .Replace("\"triggered_at\":\"2026-12-03T09:00:00.123456+00:00\"", "\"triggered_at\":null")
                .Replace("\"dominant_risk_category\":\"sanctions\"", "\"dominant_risk_category\":null")
                .Replace("\"transaction_id\":\"cccccccc-0000-4000-8000-000000000001\"", "\"transaction_id\":null");

            var alert = Assert.IsType<WalletAlertTriggeredEvent>(SignAndVerify(Body("wallet.alert.triggered", fields)));
            Assert.Equal("some_future_event", alert.AlertEvent);
            Assert.Equal("SOME_FUTURE_STATUS", alert.AlertStatus);
            Assert.Equal("SOME_FUTURE_CODE", alert.AlertCode);
            Assert.Equal("SOME_FUTURE_SEVERITY", alert.Severity);
            Assert.Equal("SOME_FUTURE_SOURCE", alert.ScreeningSource);
            Assert.Null(alert.TriggeredAt);
            Assert.Null(alert.DominantRiskCategory);
            Assert.Null(alert.TransactionId);
            Assert.Equal(JsonValueKind.Null, alert.Payload.GetProperty("triggered_at").ValueKind);
            Assert.Equal(92L, alert.RiskScore);
        }

        [Fact]
        public void WalletAlertTriggeredRejectsATamperedBody()
        {
            var body = Body("wallet.alert.triggered", WalletAlertFields);
            var headers = SignedHeaders(body);
            var tampered = body.Replace("\"risk_score\":92", "\"risk_score\":1");

            Assert.NotEqual(body, tampered);
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAt(tampered, headers)));
        }

        [Theory]
        [InlineData("92.0")]
        [InlineData("9.2e1")]
        public void WalletAlertTriggeredReadsAReEncodedWholeRiskScore(string reEncoded)
        {
            // Signed as Didit sends it, then re-encoded by middleware before the receiver verifies the parsed JSON.
            var body = Body("wallet.alert.triggered", WalletAlertFields);
            var headers = SignedHeaders(body);
            var reEncodedBody = body.Replace("\"risk_score\":92", "\"risk_score\":" + reEncoded);
            Assert.NotEqual(body, reEncodedBody);

            var parsed = Assert.IsType<WalletAlertTriggeredEvent>(VerifyParsedAt(reEncodedBody, headers));
            Assert.Equal(WebhookSignature.Canonical, parsed.VerifiedBy);
            Assert.Equal(92L, parsed.RiskScore);

            var raw = Assert.IsType<WalletAlertTriggeredEvent>(VerifyAt(reEncodedBody, headers));
            Assert.Equal(WebhookSignature.Canonical, raw.VerifiedBy);
            Assert.Equal(92L, raw.RiskScore);
        }

        [Fact]
        public void WalletAlertTriggeredNeverRoundsAFractionalRiskScore()
        {
            var fields = WalletAlertFields.Replace("\"risk_score\":92", "\"risk_score\":92.5");

            var alert = Assert.IsType<WalletAlertTriggeredEvent>(SignAndVerify(Body("wallet.alert.triggered", fields)));
            Assert.Null(alert.RiskScore);
            Assert.Equal(92.5, alert.Payload.GetProperty("risk_score").GetDouble());
        }

        [Theory]
        // signedToken, token, expectedRaw
        [InlineData("92", "92.000000000000001", null)]
        [InlineData("9007199254740992", "9007199254740993.0", 9007199254740993L)]
        [InlineData("9223372036854775808", "9223372036854775807.0", long.MaxValue)]
        public void WalletAlertRejectsAmbiguousScoresOnlyForCanonicalSignatures(string signedToken, string token, long? expectedRaw)
        {
            var body = Body("wallet.alert.triggered", "\"risk_score\":" + signedToken);
            var changed = Body("wallet.alert.triggered", "\"risk_score\":" + token);
            var headers = SignedHeaders(body);
            Assert.Equal(DiditWebhooks.Canonicalize(body), DiditWebhooks.Canonicalize(changed));
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyParsedAt(changed, headers)));
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyAt(changed, headers)));

            var raw = Assert.IsType<WalletAlertTriggeredEvent>(SignAndVerify(changed));
            Assert.Equal(WebhookSignature.RawBody, raw.VerifiedBy);
            Assert.Equal(expectedRaw, raw.RiskScore);
        }

        [Fact]
        public void CanonicalVerificationChecksNestedWholeNumberFields()
        {
            var body = Body("bank.data.updated", "\"accounts\":[{\"added\":92.000000000000001}]");
            Assert.Equal(WebhookVerificationReason.InvalidSignature, Reason(() => VerifyParsedAt(body, SignedHeaders(body))));
        }

        [Fact]
        public void WalletAlertToleratesMalformedFields()
        {
            var body = Body("wallet.alert.triggered", "\"risk_score\":\"92\",\"sanctions_hit\":1,\"triggered_at\":\"invalid\"");
            var alert = Assert.IsType<WalletAlertTriggeredEvent>(SignAndVerify(body));
            Assert.Null(alert.RiskScore);
            Assert.Null(alert.SanctionsHit);
            Assert.Null(alert.TriggeredAt);
            Assert.Equal("92", alert.Payload.GetProperty("risk_score").GetString());
        }

        [Fact]
        public void WholeNumberFieldsAcceptADecimalSpelling()
        {
            var verified = SignAndVerify(Body("status.updated", "\"session_id\":\"s-1\",\"status\":\"Approved\",\"workflow_version\":3.0"));

            var session = Assert.IsType<SessionStatusUpdatedEvent>(verified);
            Assert.Equal(3, session.WorkflowVersion);
        }

        [Fact]
        public void ActivityCreatedKeepsItsFieldsInThePayload()
        {
            var verified = SignAndVerify(Body("activity.created", "\"activity_id\":\"a-1\",\"activity_type\":\"VERIFICATION_COMPLETED\""));

            var activity = Assert.IsType<ActivityCreatedEvent>(verified);
            Assert.Equal("a-1", activity.Payload.GetProperty("activity_id").GetString());
        }

        [Fact]
        public void WorkflowComplianceChangedMapsItsFields()
        {
            var verified = SignAndVerify(Body(
                "workflow.compliance_changed",
                "\"workflow_id\":\"wf-1\",\"workflow_version\":4,\"workflow_label\":\"Onboarding\","
                + "\"transition\":{\"from\":\"compliant\",\"to\":\"non_compliant\"},\"severity\":\"critical\",\"kb_version\":\"2026.10\""));

            var compliance = Assert.IsType<WorkflowComplianceChangedEvent>(verified);
            Assert.Equal("wf-1", compliance.WorkflowId);
            Assert.Equal(4, compliance.WorkflowVersion);
            Assert.Equal("Onboarding", compliance.WorkflowLabel);
            Assert.Equal("compliant", compliance.FromStatus);
            Assert.Equal("non_compliant", compliance.ToStatus);
            Assert.Equal("critical", compliance.Severity);
            Assert.Equal("2026.10", compliance.KbVersion);
        }

        [Fact]
        public void KybRegistrySearchResolvedIsNamedByEventType()
        {
            var body = "{\"created_at\":" + Text(Timestamp) + ",\"event_id\":\"evt-9\",\"event_type\":\"kyb.registry_search.resolved\","
                + "\"kyb_registry\":{\"companies\":[]},\"metadata\":{\"source\":\"onboarding\"},\"request_id\":\"r-1\","
                + "\"search_resolved\":true,\"search_status\":\"resolved\",\"timestamp\":" + Text(Timestamp) + ",\"vendor_data\":\"company-1234\"}";

            var verified = SignAndVerify(body);

            var search = Assert.IsType<KybRegistrySearchResolvedEvent>(verified);
            Assert.Equal("kyb.registry_search.resolved", search.WebhookType);
            Assert.Equal("r-1", search.RequestId);
            Assert.Equal("company-1234", search.VendorData);
            Assert.Equal("onboarding", search.Metadata!.Value.GetProperty("source").GetString());
            Assert.Equal("resolved", search.SearchStatus);
            Assert.True(search.SearchResolved);
            Assert.Equal(JsonValueKind.Array, search.KybRegistry!.Value.GetProperty("companies").ValueKind);
        }

        [Theory]
        [InlineData("transaction_rule_suggestions.created")]
        [InlineData("auth.login")]
        [InlineData("something.new")]
        public void UnknownTypesKeepTheRawPayload(string webhookType)
        {
            var verified = SignAndVerify(Body(webhookType, "\"run_id\":\"run-1\""));

            var unknown = Assert.IsType<UnknownEvent>(verified);
            Assert.Equal(webhookType, unknown.WebhookType);
            Assert.Equal("evt-1", unknown.EventId);
            Assert.Equal("run-1", unknown.Payload.GetProperty("run_id").GetString());
        }

        [Fact]
        public void MissingWebhookTypeIsUnknown()
        {
            var verified = SignAndVerify("{\"event_id\":\"evt-1\",\"timestamp\":" + Text(Timestamp) + "}");

            Assert.Equal(string.Empty, Assert.IsType<UnknownEvent>(verified).WebhookType);
        }

        [Fact]
        public void FieldsOfAnUnexpectedTypeReadAsNull()
        {
            var verified = SignAndVerify(
                "{\"application_id\":7,\"created_at\":\"2026-10-17T12:00:00Z\",\"environment\":false,\"event_id\":{},\"timestamp\":" + Text(Timestamp)
                + ",\"webhook_type\":\"status.updated\",\"session_id\":42,\"status\":[\"Approved\"],\"workflow_version\":\"3\","
                + "\"metadata\":null,\"decision\":null,\"resubmit_info\":null,\"vendor_data\":1.5}");

            var session = Assert.IsType<SessionStatusUpdatedEvent>(verified);
            Assert.Null(session.ApplicationId);
            Assert.Null(session.CreatedAt);
            Assert.Null(session.Environment);
            Assert.Null(session.EventId);
            Assert.Null(session.SessionId);
            Assert.Null(session.Status);
            Assert.Null(session.WorkflowVersion);
            Assert.Null(session.Metadata);
            Assert.Null(session.Decision);
            Assert.Null(session.ResubmitInfo);
            Assert.Null(session.VendorData);
        }

        [Fact]
        public void TransactionFieldsOfAnUnexpectedTypeReadAsNull()
        {
            var verified = SignAndVerify(Body("transaction.created", "\"score\":\"75\",\"amount\":true,\"txn_id\":5"));

            var transaction = Assert.IsType<TransactionCreatedEvent>(verified);
            Assert.Null(transaction.Score);
            Assert.Null(transaction.Amount);
            Assert.Null(transaction.TxnId);
        }

        [Fact]
        public void DuplicateKeysReadTheLastValue()
        {
            var verified = SignAndVerify(Body("status.updated", "\"status\":\"In Review\",\"status\":\"Approved\""));

            Assert.Equal("Approved", Assert.IsType<SessionStatusUpdatedEvent>(verified).Status);
        }

        [Fact]
        public void EventsCanBeBuiltForTests()
        {
            var built = new SessionStatusUpdatedEvent
            {
                SessionId = "s-1",
                Status = "Approved",
                VerifiedBy = WebhookSignature.Simple,
            };

            Assert.False(built.IsBodyAuthenticated);
            Assert.Equal(string.Empty, built.WebhookType);
            Assert.Equal(built with { }, built);
            Assert.True(new UnknownEvent().IsBodyAuthenticated);
        }

        [Fact]
        public void EnvironmentConstantsMatchTheWire()
        {
            Assert.Equal("live", WebhookEnvironment.Live);
            Assert.Equal("sandbox", WebhookEnvironment.Sandbox);
        }

        [Fact]
        public void BankLinkEventsReadTheirNestedData()
        {
            var verified = SignAndVerify(Body(
                "bank.link.failed",
                "\"data\":{\"link_id\":\"link-1\",\"status\":\"failed\",\"connection_id\":null,\"check_id\":null,"
                + "\"error_code\":\"duplicate_conflict\"}"));

            var failed = Assert.IsType<BankLinkFailedEvent>(verified);
            Assert.Equal("link-1", failed.LinkId);
            Assert.Equal("failed", failed.Status);
            Assert.Null(failed.ConnectionId);
            Assert.Null(failed.CheckId);
            Assert.Equal("duplicate_conflict", failed.ErrorCode);
        }

        [Theory]
        [InlineData("bank.link.completed", "\"connection_id\":\"c-1\",\"connection_ids\":[\"c-1\",\"c-2\"]", new[] { "c-1", "c-2" })]
        [InlineData("bank.link.completed", "\"connection_id\":\"c-1\",\"connection_ids\":[\"c-1\"]", new[] { "c-1" })]
        [InlineData("bank.link.cancelled", "\"connection_id\":null,\"connection_ids\":[]", new string[0])]
        [InlineData("bank.link.expired", "\"connection_id\":null,\"connection_ids\":[]", new string[0])]
        [InlineData("bank.link.failed", "\"connection_id\":null,\"connection_ids\":[]", new string[0])]
        [InlineData("bank.link.completed", "\"connection_id\":\"c-1\"", null)]
        [InlineData("bank.link.failed", "\"connection_id\":null", null)]
        public void BankLinkEventsReadConnectionIds(string type, string fields, string[]? expected)
        {
            var verified = SignAndVerify(Body(
                type,
                "\"data\":{\"link_id\":\"link-1\"," + fields + "}"));

            var link = Assert.IsAssignableFrom<BankLinkEvent>(verified);
            Assert.Equal(expected, link.ConnectionIds);
        }

        [Fact]
        public void BankLinkConnectionIdsSkipAnEntryThatIsNotValidUnicode()
        {
            // A lone surrogate escape passes JSON parsing; reading it must not make the event factory throw.
            var body = Body(
                "bank.link.completed",
                "\"data\":{\"link_id\":\"link-1\",\"connection_id\":\"c-1\",\"connection_ids\":[\"c-1\",\"\\ud800\",\"c-2\"]}");
            var timestamp = Text(System.Text.Json.JsonDocument.Parse(body).RootElement.GetProperty("timestamp").GetInt64());

            // Only the raw-body signature: the canonical form cannot encode a lone surrogate.
            var verified = VerifyAt(body, new System.Collections.Generic.Dictionary<string, string> { ["X-Signature"] = Hmac(Secret, body), ["X-Timestamp"] = timestamp });

            var link = Assert.IsAssignableFrom<BankLinkEvent>(verified);
            Assert.Equal(new[] { "c-1", "c-2" }, link.ConnectionIds);
        }

        [Fact]
        public void BankConnectionEventsReadTheirTopLevelData()
        {
            var verified = SignAndVerify(Body(
                "bank.connection.consent_expiring",
                "\"connection_id\":\"connection-1\",\"days_left\":7,\"consent_expires_at\":\"2027-05-20T12:04:11Z\","
                + "\"renew_by\":\"2027-05-20T12:04:11Z\""));

            var expiring = Assert.IsType<BankConnectionConsentExpiringEvent>(verified);
            Assert.Equal("connection-1", expiring.ConnectionId);
            Assert.Equal(7L, expiring.DaysLeft);
            Assert.Equal(DateTimeOffset.Parse("2027-05-20T12:04:11Z", System.Globalization.CultureInfo.InvariantCulture), expiring.ConsentExpiresAt);
            Assert.Equal(expiring.ConsentExpiresAt, expiring.RenewBy);
        }

        [Fact]
        public void BankSyncEventsReadTheirCountsAndDates()
        {
            var verified = SignAndVerify(Body(
                "bank.data.updated",
                "\"connection_id\":\"connection-1\",\"sync_id\":\"sync-1\",\"trigger\":\"scheduled\","
                + "\"accounts\":[{\"account_id\":\"account-1\",\"added\":3,\"modified\":1,\"removed\":2}],"
                + "\"balances_changed\":true"));

            var dataUpdated = Assert.IsType<BankDataUpdatedEvent>(verified);
            Assert.Equal("connection-1", dataUpdated.ConnectionId);
            Assert.Equal("sync-1", dataUpdated.SyncId);
            Assert.Equal("scheduled", dataUpdated.Trigger);
            Assert.True(dataUpdated.BalancesChanged);
            var account = Assert.Single(dataUpdated.Accounts!);
            Assert.Equal("account-1", account.AccountId);
            Assert.Equal(3L, account.Added);
            Assert.Equal(1L, account.Modified);
            Assert.Equal(2L, account.Removed);
        }

        [Fact]
        public void BankSyncFailureReadsItsDate()
        {
            var verified = SignAndVerify(Body(
                "bank.sync.failed",
                "\"connection_id\":\"connection-1\",\"sync_id\":\"sync-1\",\"error_code\":\"bank_unavailable\","
                + "\"failing_since\":\"2027-03-01T00:00:00Z\""));

            var failed = Assert.IsType<BankSyncFailedEvent>(verified);
            Assert.Equal("bank_unavailable", failed.ErrorCode);
            Assert.Equal(DateTimeOffset.Parse("2027-03-01T00:00:00Z", System.Globalization.CultureInfo.InvariantCulture), failed.FailingSince);
        }

        private static string Body(string webhookType, string fields) =>
            "{" + Envelope + ",\"webhook_type\":\"" + webhookType + "\"," + fields + "}";
    }
}
