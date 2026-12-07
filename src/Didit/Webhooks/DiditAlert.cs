using System;
using System.Globalization;
using System.Text.Json;
using Didit.Internal;

namespace Didit
{
    /// <summary>
    /// A verified alert webhook (<c>alert.*</c>), returned by <see cref="DiditWebhooks.VerifyAlert(byte[], Func{string, string?}, string, TimeSpan?)"/>.
    /// Match on the subtype (<see cref="VerificationInReviewAlert"/>, <see cref="ServiceDegradedAlert"/>, ...); any type this
    /// SDK version does not know is an <see cref="UnknownAlert"/>. Fields of an unexpected JSON type read as <c>null</c>; the
    /// whole body is always available in <see cref="Payload"/>, and the whole <c>data</c> object in <see cref="AlertData.Payload"/>.
    /// </summary>
    public abstract record DiditAlert
    {
        private protected DiditAlert()
        {
        }

        private protected DiditAlert(JsonElement payload)
        {
            Payload = payload;
            WebhookType = WebhookJson.GetString(payload, "webhook_type") ?? string.Empty;
            AlertId = WebhookJson.GetString(payload, "alert_id");
            CreatedAt = WebhookJson.GetInt64(payload, "created_at");
            Severity = WebhookJson.GetString(payload, "severity");
            Title = WebhookJson.GetString(payload, "title");
            Subtitle = WebhookJson.GetString(payload, "subtitle");
            Url = WebhookJson.GetString(payload, "url");
            if (WebhookJson.GetObject(payload, "organization") is { } organization)
            {
                Organization = new AlertOrganization
                {
                    Id = WebhookJson.GetString(organization, "id"),
                    Name = WebhookJson.GetString(organization, "name"),
                };
            }

            if (WebhookJson.GetObject(payload, "data") is { } data)
            {
                Data = new AlertData
                {
                    Event = WebhookJson.GetString(data, "event"),
                    Label = WebhookJson.GetString(data, "label"),
                    Value = WebhookJson.GetString(data, "value"),
                    Payload = data,
                };
            }
        }

        /// <summary>The alert type as sent (<c>webhook_type</c>), for example <c>alert.billing.low_balance</c>.</summary>
        public string WebhookType { get; init; } = string.Empty;

        /// <summary>Unique alert id (<c>alert_id</c>), the same on every retry. Use it to discard duplicate deliveries.</summary>
        public string? AlertId { get; init; }

        /// <summary>When Didit created the alert (<c>created_at</c>), in unix seconds. The same on every retry.</summary>
        public long? CreatedAt { get; init; }

        /// <summary><c>info</c>, <c>warning</c> or <c>critical</c> (<c>severity</c>); see <see cref="AlertSeverity"/>.</summary>
        public string? Severity { get; init; }

        /// <summary>The organization the alert belongs to (<c>organization</c>).</summary>
        public AlertOrganization? Organization { get; init; }

        /// <summary>Short English headline (<c>title</c>).</summary>
        public string? Title { get; init; }

        /// <summary>English explanation (<c>subtitle</c>). May be empty.</summary>
        public string? Subtitle { get; init; }

        /// <summary>What the alert is about (<c>data</c>).</summary>
        public AlertData? Data { get; init; }

        /// <summary>Link to the related page in the Didit console (<c>url</c>).</summary>
        public string? Url { get; init; }

        /// <summary>The whole verified body, including fields this SDK version has no property for.</summary>
        public JsonElement Payload { get; init; }
    }

    /// <summary>The <c>organization</c> of an alert.</summary>
    public sealed record AlertOrganization
    {
        /// <summary>The organization id (<c>id</c>), a UUID.</summary>
        public string? Id { get; init; }

        /// <summary>The organization name (<c>name</c>). May be empty.</summary>
        public string? Name { get; init; }
    }

    /// <summary>
    /// The <c>data</c> of an alert: the keys every alert carries. Keys some alert types add are properties of those alert
    /// types; any other key is readable in <see cref="Payload"/>.
    /// </summary>
    public sealed record AlertData
    {
        /// <summary>The event key (<c>event</c>), for example <c>session_in_review</c>.</summary>
        public string? Event { get; init; }

        /// <summary>English label of what the alert concerns (<c>label</c>), for example <c>Session</c>.</summary>
        public string? Label { get; init; }

        /// <summary>Display value for the label (<c>value</c>), for example <c>#1042</c>.</summary>
        public string? Value { get; init; }

        /// <summary>The whole <c>data</c> object, including keys this SDK version has no property for.</summary>
        public JsonElement Payload { get; init; }
    }

    /// <summary>The values of <see cref="DiditAlert.Severity"/>.</summary>
    public static class AlertSeverity
    {
        /// <summary>For information.</summary>
        public const string Info = "info";

        /// <summary>Needs attention.</summary>
        public const string Warning = "warning";

        /// <summary>Needs attention now.</summary>
        public const string Critical = "critical";
    }

    /// <summary><c>alert.verification.in_review</c>: a verification was completed and flagged for manual review.</summary>
    public sealed record VerificationInReviewAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public VerificationInReviewAlert()
        {
        }

        internal VerificationInReviewAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary><c>alert.business_verification.in_review</c>: a business verification needs manual review.</summary>
    public sealed record BusinessVerificationInReviewAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public BusinessVerificationInReviewAlert()
        {
        }

        internal BusinessVerificationInReviewAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary><c>alert.transaction.held</c>: transaction monitoring rules flagged a transaction for review.</summary>
    public sealed record TransactionHeldAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public TransactionHeldAlert()
        {
        }

        internal TransactionHeldAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary><c>alert.aml.monitoring_hit</c>: ongoing AML monitoring found a new hit.</summary>
    public sealed record AmlMonitoringHitAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public AmlMonitoringHitAlert()
        {
        }

        internal AmlMonitoringHitAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary><c>alert.billing.low_balance</c>: the organization's balance dropped below its threshold.</summary>
    public sealed record BillingLowBalanceAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public BillingLowBalanceAlert()
        {
        }

        internal BillingLowBalanceAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary>
    /// <c>alert.billing.bank_connections_ending</c>: ongoing bank connections end unless the coming month is paid. Until they
    /// end, <see cref="AlertData.Label"/> is <c>Deadline</c> and <see cref="AlertData.Value"/> its date; afterwards the label is
    /// <c>Ended on</c>.
    /// </summary>
    public sealed record BillingBankConnectionsEndingAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public BillingBankConnectionsEndingAlert()
        {
        }

        internal BillingBankConnectionsEndingAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary><c>alert.billing.autorefill_failed</c>: an automatic top-up failed because the card was declined.</summary>
    public sealed record BillingAutorefillFailedAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public BillingAutorefillFailedAlert()
        {
        }

        internal BillingAutorefillFailedAlert(JsonElement payload)
            : base(payload)
        {
            Paused = Data is { } data ? WebhookJson.GetBoolean(data.Payload, "paused") : null;
        }

        /// <summary>Whether automatic top-ups are paused until the card is updated (<c>data.paused</c>).</summary>
        public bool? Paused { get; init; }
    }

    /// <summary><c>alert.billing.backup_card_charged</c>: a declined automatic charge was paid with a backup card.</summary>
    public sealed record BillingBackupCardChargedAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public BillingBackupCardChargedAlert()
        {
        }

        internal BillingBackupCardChargedAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary><c>alert.webhook.delivery_failing</c>: deliveries to one of your verification webhook endpoints are failing.</summary>
    public sealed record WebhookDeliveryFailingAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public WebhookDeliveryFailingAlert()
        {
        }

        internal WebhookDeliveryFailingAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary>
    /// A service status alert: <see cref="ServiceDegradedAlert"/> or <see cref="ServiceRecoveredAlert"/>. The incident fields
    /// come from <c>data</c> and match <c>GET /v3/status/</c>.
    /// </summary>
    public abstract record ServiceStatusAlert : DiditAlert
    {
        private protected ServiceStatusAlert()
        {
        }

        private protected ServiceStatusAlert(JsonElement payload)
            : base(payload)
        {
            if (Data is not { } data)
            {
                return;
            }

            var values = data.Payload;
            Service = WebhookJson.GetString(values, "service");
            Status = WebhookJson.GetString(values, "status");
            IncidentId = WebhookJson.GetString(values, "incident_id");
            ServiceName = WebhookJson.GetString(values, "service_name");
            State = WebhookJson.GetString(values, "state");
            Affected = WebhookJson.GetString(values, "affected");
            CountryName = WebhookJson.GetString(values, "country_name");
            StartedAt = ReadDateTime(values, "started_at");
            ResolvedAt = ReadDateTime(values, "resolved_at");
            DurationMinutes = WebhookJson.GetInt64(values, "duration_minutes");
            IncidentTitle = WebhookJson.GetString(values, "title");
            IncidentBody = WebhookJson.GetString(values, "body");
        }

        /// <summary>The service key from <c>GET /v3/status/</c> (<c>data.service</c>).</summary>
        public string? Service { get; init; }

        /// <summary><c>degraded</c> or <c>down</c> on a degraded alert, <c>recovered</c> on a recovered one (<c>data.status</c>).</summary>
        public string? Status { get; init; }

        /// <summary>The incident id from <c>GET /v3/status/</c> (<c>data.incident_id</c>).</summary>
        public string? IncidentId { get; init; }

        /// <summary>English service name (<c>data.service_name</c>).</summary>
        public string? ServiceName { get; init; }

        /// <summary><c>degraded</c> or <c>down</c>; a resolved incident keeps its last state (<c>data.state</c>).</summary>
        public string? State { get; init; }

        /// <summary>The affected scope, such as a registry (<c>data.affected</c>). May be empty.</summary>
        public string? Affected { get; init; }

        /// <summary>The affected country in English (<c>data.country_name</c>). May be empty.</summary>
        public string? CountryName { get; init; }

        /// <summary>When the incident started (<c>data.started_at</c>).</summary>
        public DateTimeOffset? StartedAt { get; init; }

        /// <summary>When the incident ended (<c>data.resolved_at</c>); <c>null</c> while it is open.</summary>
        public DateTimeOffset? ResolvedAt { get; init; }

        /// <summary>Whole minutes from start to recovery (<c>data.duration_minutes</c>); <c>null</c> while the incident is open.</summary>
        public long? DurationMinutes { get; init; }

        /// <summary>English incident headline (<c>data.title</c>).</summary>
        public string? IncidentTitle { get; init; }

        /// <summary>English incident description (<c>data.body</c>).</summary>
        public string? IncidentBody { get; init; }

        private static DateTimeOffset? ReadDateTime(JsonElement payload, string name)
        {
            var text = WebhookJson.GetString(payload, name);
            return text is not null
                && DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var value)
                    ? value
                    : null;
        }
    }

    /// <summary><c>alert.service.degraded</c>: a service your organization uses is degraded or down.</summary>
    public sealed record ServiceDegradedAlert : ServiceStatusAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public ServiceDegradedAlert()
        {
        }

        internal ServiceDegradedAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary><c>alert.service.recovered</c>: the service is back to normal.</summary>
    public sealed record ServiceRecoveredAlert : ServiceStatusAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public ServiceRecoveredAlert()
        {
        }

        internal ServiceRecoveredAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary><c>alert.test</c>: someone clicked Send test on the destination.</summary>
    public sealed record TestAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public TestAlert()
        {
        }

        internal TestAlert(JsonElement payload)
            : base(payload)
        {
        }
    }

    /// <summary>
    /// An alert of a type this SDK version does not know. <see cref="DiditAlert.WebhookType"/> names it and
    /// <see cref="DiditAlert.Payload"/> holds the whole body.
    /// </summary>
    public sealed record UnknownAlert : DiditAlert
    {
        /// <summary>Creates an empty alert, for tests.</summary>
        public UnknownAlert()
        {
        }

        internal UnknownAlert(JsonElement payload)
            : base(payload)
        {
        }
    }
}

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
