using System;
using System.Text.Json;
using Didit.Internal;

namespace Didit
{
    /// <summary><c>wallet.alert.triggered</c>: a screened wallet's alert opened, reopened or got worse.</summary>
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
            RiskScore = WebhookJson.GetInt64(payload, "risk_score");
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

        /// <summary>What happened to the alert: <c>opened</c>, <c>reopened</c> or <c>worsened</c> (<c>alert_event</c>).</summary>
        public string? AlertEvent { get; init; }

        /// <summary>The review status: <c>OPEN</c>, <c>UNDER_REVIEW</c>, <c>ESCALATED</c> or <c>CLEARED</c> (<c>alert_status</c>).</summary>
        public string? AlertStatus { get; init; }

        /// <summary>What raised the alert: <c>HIGH_WALLET_RISK_SCORE</c> or <c>SANCTIONS_EXPOSURE</c> (<c>alert_code</c>).</summary>
        public string? AlertCode { get; init; }

        /// <summary>The alert code's English label (<c>alert_title</c>).</summary>
        public string? AlertTitle { get; init; }

        /// <summary>The wallet's risk score, 0 to 100 (<c>risk_score</c>).</summary>
        public long? RiskScore { get; init; }

        /// <summary>The severity: <c>UNKNOWN</c>, <c>LOW</c>, <c>MEDIUM</c>, <c>HIGH</c> or <c>CRITICAL</c> (<c>severity</c>).</summary>
        public string? Severity { get; init; }

        /// <summary>Whether the screening found sanctions exposure (<c>sanctions_hit</c>).</summary>
        public bool? SanctionsHit { get; init; }

        /// <summary>When the alert was last triggered; <c>null</c> when not known (<c>triggered_at</c>).</summary>
        public DateTimeOffset? TriggeredAt { get; init; }

        /// <summary>The screened address id (<c>screened_address_id</c>).</summary>
        public string? ScreenedAddressId { get; init; }

        /// <summary>The wallet address, as it was screened (<c>wallet_address</c>).</summary>
        public string? WalletAddress { get; init; }

        /// <summary>The chain of the wallet (<c>blockchain</c>).</summary>
        public string? Blockchain { get; init; }

        /// <summary>The wallet's main risk category; <c>null</c> when the screening named none (<c>dominant_risk_category</c>).</summary>
        public string? DominantRiskCategory { get; init; }

        /// <summary>Whether ongoing monitoring is on for the address (<c>ongoing_monitoring</c>).</summary>
        public bool? OngoingMonitoring { get; init; }

        /// <summary>Where the last screening came from: <c>API</c>, <c>MANUAL</c>, <c>TRANSACTION</c> or <c>MONITORING</c> (<c>screening_source</c>).</summary>
        public string? ScreeningSource { get; init; }

        /// <summary>The transaction the wallet was screened for; <c>null</c> outside transactions (<c>transaction_id</c>).</summary>
        public string? TransactionId { get; init; }
    }
}
