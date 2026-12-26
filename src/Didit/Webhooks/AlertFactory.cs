using System.Text.Json;

namespace Didit.Internal
{
    /// <summary>Maps a verified alert body to its typed alert. Never throws: unexpected shapes read as <c>null</c>.</summary>
    internal static class AlertFactory
    {
        public static DiditAlert Create(JsonElement payload) =>
            WebhookJson.GetString(payload, "webhook_type") switch
            {
                "alert.verification.in_review" => new VerificationInReviewAlert(payload),
                "alert.business_verification.in_review" => new BusinessVerificationInReviewAlert(payload),
                "alert.transaction.held" => new TransactionHeldAlert(payload),
                "alert.aml.monitoring_hit" => new AmlMonitoringHitAlert(payload),
                "alert.billing.low_balance" => new BillingLowBalanceAlert(payload),
                "alert.billing.bank_connections_ending" => new BillingBankConnectionsEndingAlert(payload),
                "alert.billing.autorefill_failed" => new BillingAutorefillFailedAlert(payload),
                "alert.billing.backup_card_charged" => new BillingBackupCardChargedAlert(payload),
                "alert.webhook.delivery_failing" => new WebhookDeliveryFailingAlert(payload),
                "alert.service.degraded" => new ServiceDegradedAlert(payload),
                "alert.service.recovered" => new ServiceRecoveredAlert(payload),
                "alert.test" => new TestAlert(payload),
                _ => new UnknownAlert(payload),
            };
    }
}
