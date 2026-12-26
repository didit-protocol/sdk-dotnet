using System;
using System.Text.Json;
using Didit.Internal;

namespace Didit
{
    /// <summary>A transaction monitoring event: <see cref="TransactionCreatedEvent"/> or <see cref="TransactionStatusUpdatedEvent"/>.</summary>
    public abstract record TransactionEvent : DiditEvent
    {
        private protected TransactionEvent()
        {
        }

        private protected TransactionEvent(JsonElement payload, WebhookSignature verifiedBy)
            : base(payload, verifiedBy)
        {
            TransactionId = WebhookJson.GetString(payload, "transaction_id");
            TxnId = WebhookJson.GetString(payload, "txn_id");
            Status = WebhookJson.GetString(payload, "status");
            Score = WebhookJson.GetDouble(payload, "score");
            Severity = WebhookJson.GetString(payload, "severity");
            Amount = WebhookJson.GetStringOrNumber(payload, "amount");
            Currency = WebhookJson.GetString(payload, "currency");
            Direction = WebhookJson.GetString(payload, "direction");
            ActionRequired = WebhookJson.GetElement(payload, "action_required");
        }

        /// <summary>Didit's id of the transaction (<c>transaction_id</c>).</summary>
        public string? TransactionId { get; init; }

        /// <summary>Your id of the transaction (<c>txn_id</c>).</summary>
        public string? TxnId { get; init; }

        /// <summary>The transaction status (<c>status</c>).</summary>
        public string? Status { get; init; }

        /// <summary>The risk score (<c>score</c>).</summary>
        public double? Score { get; init; }

        /// <summary>The severity (<c>severity</c>), for example <c>low</c> or <c>high</c>.</summary>
        public string? Severity { get; init; }

        /// <summary>The amount as a decimal string (<c>amount</c>), never converted to a binary floating-point number.</summary>
        public string? Amount { get; init; }

        /// <summary>The currency (<c>currency</c>).</summary>
        public string? Currency { get; init; }

        /// <summary><c>inbound</c> or <c>outbound</c> (<c>direction</c>).</summary>
        public string? Direction { get; init; }

        /// <summary>
        /// What the end user must do before the transaction can proceed (<c>action_required</c>), for example a wallet
        /// ownership proof or a verification session; <c>null</c> when nothing is required.
        /// </summary>
        public JsonElement? ActionRequired { get; init; }
    }

    /// <summary><c>transaction.created</c>: a transaction was created and screened.</summary>
    public sealed record TransactionCreatedEvent : TransactionEvent
    {
        /// <summary>Creates an empty event, for tests.</summary>
        public TransactionCreatedEvent()
        {
        }

        internal TransactionCreatedEvent(JsonElement payload, WebhookSignature verifiedBy)
            : base(payload, verifiedBy)
        {
        }
    }

    /// <summary><c>transaction.status.updated</c>: a transaction's status changed.</summary>
    public sealed record TransactionStatusUpdatedEvent : TransactionEvent
    {
        /// <summary>Creates an empty event, for tests.</summary>
        public TransactionStatusUpdatedEvent()
        {
        }

        internal TransactionStatusUpdatedEvent(JsonElement payload, WebhookSignature verifiedBy)
            : base(payload, verifiedBy)
        {
        }
    }

    /// <summary><c>travel_rule.status.updated</c>: the Travel Rule exchange of a transaction changed status.</summary>
    public sealed record TravelRuleStatusUpdatedEvent : DiditEvent
    {
        /// <summary>Creates an empty event, for tests.</summary>
        public TravelRuleStatusUpdatedEvent()
        {
        }

        internal TravelRuleStatusUpdatedEvent(JsonElement payload, WebhookSignature verifiedBy)
            : base(payload, verifiedBy)
        {
            TransactionId = WebhookJson.GetString(payload, "transaction_id");
            TxnId = WebhookJson.GetString(payload, "txn_id");
            TravelRuleStatus = WebhookJson.GetString(payload, "travel_rule_status");
            Rail = WebhookJson.GetString(payload, "rail");
            Direction = WebhookJson.GetString(payload, "direction");
        }

        /// <summary>Didit's id of the transaction (<c>transaction_id</c>).</summary>
        public string? TransactionId { get; init; }

        /// <summary>Your id of the transaction (<c>txn_id</c>).</summary>
        public string? TxnId { get; init; }

        /// <summary>The Travel Rule exchange status (<c>travel_rule_status</c>), for example <c>COMPLETED</c>.</summary>
        public string? TravelRuleStatus { get; init; }

        /// <summary>The Travel Rule rail (<c>rail</c>), for example <c>TRP</c>; empty when none was chosen.</summary>
        public string? Rail { get; init; }

        /// <summary><c>inbound</c> or <c>outbound</c> (<c>direction</c>).</summary>
        public string? Direction { get; init; }
    }

    /// <summary><c>wallet.alert.triggered</c>: the alert of a screened crypto wallet opened, reopened or got worse.</summary>
    public sealed record WalletAlertTriggeredEvent : DiditEvent
    {
        /// <summary>Creates an empty event, for tests.</summary>
        public WalletAlertTriggeredEvent()
        {
        }

        internal WalletAlertTriggeredEvent(JsonElement payload, WebhookSignature verifiedBy)
            : base(payload, verifiedBy)
        {
            AlertId = WebhookJson.GetString(payload, "alert_id");
            AlertEvent = WebhookJson.GetString(payload, "alert_event");
            AlertStatus = WebhookJson.GetString(payload, "alert_status");
            AlertCode = WebhookJson.GetString(payload, "alert_code");
            AlertTitle = WebhookJson.GetString(payload, "alert_title");
            RiskScore = WebhookJson.GetInt64(payload, "risk_score", verifiedBy);
            Severity = WebhookJson.GetString(payload, "severity");
            SanctionsHit = WebhookJson.GetBoolean(payload, "sanctions_hit");
            TriggeredAt = BankEventReader.ReadDateTime(payload, "triggered_at");
            ScreenedAddressId = WebhookJson.GetString(payload, "screened_address_id");
            WalletAddress = WebhookJson.GetString(payload, "wallet_address");
            Blockchain = WebhookJson.GetString(payload, "blockchain");
            DominantRiskCategory = WebhookJson.GetString(payload, "dominant_risk_category");
            OngoingMonitoring = WebhookJson.GetBoolean(payload, "ongoing_monitoring");
            ScreeningSource = WebhookJson.GetString(payload, "screening_source");
            TransactionId = WebhookJson.GetString(payload, "transaction_id");
        }

        /// <summary>The alert id (<c>alert_id</c>).</summary>
        public string? AlertId { get; init; }

        /// <summary>What happened to the alert (<c>alert_event</c>): <c>opened</c>, <c>reopened</c> or <c>worsened</c>.</summary>
        public string? AlertEvent { get; init; }

        /// <summary>The alert's review status (<c>alert_status</c>): <c>OPEN</c>, <c>UNDER_REVIEW</c>, <c>ESCALATED</c> or <c>CLEARED</c>.</summary>
        public string? AlertStatus { get; init; }

        /// <summary>What raised the alert (<c>alert_code</c>): <c>HIGH_WALLET_RISK_SCORE</c> or <c>SANCTIONS_EXPOSURE</c>.</summary>
        public string? AlertCode { get; init; }

        /// <summary>The alert code's English label (<c>alert_title</c>).</summary>
        public string? AlertTitle { get; init; }

        /// <summary>The wallet's risk score, 0 to 100 (<c>risk_score</c>).</summary>
        public long? RiskScore { get; init; }

        /// <summary>The risk severity (<c>severity</c>), for example <c>CRITICAL</c>.</summary>
        public string? Severity { get; init; }

        /// <summary>Whether the screening found sanctions exposure (<c>sanctions_hit</c>).</summary>
        public bool? SanctionsHit { get; init; }

        /// <summary>When the screening that triggered the alert ran (<c>triggered_at</c>); <c>null</c> when unknown.</summary>
        public DateTimeOffset? TriggeredAt { get; init; }

        /// <summary>The screened address id (<c>screened_address_id</c>).</summary>
        public string? ScreenedAddressId { get; init; }

        /// <summary>The wallet address, as it was screened (<c>wallet_address</c>).</summary>
        public string? WalletAddress { get; init; }

        /// <summary>The blockchain (<c>blockchain</c>), for example <c>BASE</c>.</summary>
        public string? Blockchain { get; init; }

        /// <summary>The wallet's main risk category (<c>dominant_risk_category</c>); <c>null</c> when the screening named none.</summary>
        public string? DominantRiskCategory { get; init; }

        /// <summary>Whether ongoing monitoring is on for the address (<c>ongoing_monitoring</c>).</summary>
        public bool? OngoingMonitoring { get; init; }

        /// <summary>Where the last screening of the address came from (<c>screening_source</c>): <c>API</c>, <c>MANUAL</c>, <c>TRANSACTION</c> or <c>MONITORING</c>.</summary>
        public string? ScreeningSource { get; init; }

        /// <summary>The transaction the wallet was screened for (<c>transaction_id</c>); <c>null</c> outside transactions.</summary>
        public string? TransactionId { get; init; }
    }
}
