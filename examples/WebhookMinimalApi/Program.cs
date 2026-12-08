// Didit webhook receiver with ASP.NET Core minimal APIs.
//
//   export DIDIT_WEBHOOK_SECRET=...   # Business Console > Developers > Webhooks
//   export DIDIT_ALERT_SECRET=whsec_... # Organization settings > Team notifications > Alert webhook (optional)
//   dotnet run --project examples/WebhookMinimalApi --urls http://localhost:5080
//
// Point the webhook destination at https://<your-host>/webhooks/didit and the Alert webhook destination at
// https://<your-host>/webhooks/didit-alerts. Each route exists only when its secret is set.
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Didit;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Didit webhook bodies are small; refuse anything larger instead of buffering it.
const int MaxBodyBytes = 256 * 1024;

// During a secret rotation, list both secrets: new first, then old.
var secrets = (Environment.GetEnvironmentVariable("DIDIT_WEBHOOK_SECRET") ?? string.Empty)
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

if (secrets.Length > 0)
{
    app.MapPost("/webhooks/didit", async (HttpRequest request, ILogger<Program> logger) =>
    {
        // Verify the raw body: X-Signature signs these exact bytes.
        var bytes = await ReadBodyAsync(request);
        if (bytes is null)
        {
            return Results.StatusCode(StatusCodes.Status413PayloadTooLarge);
        }

        var body = System.Text.Encoding.UTF8.GetString(bytes);

        DiditEvent evt;
        try
        {
            evt = DiditWebhooks.Verify(body, name => request.Headers[name].FirstOrDefault(), secrets);
        }
        catch (WebhookVerificationException error)
        {
            logger.LogWarning("Rejected a Didit webhook: {Reason}", error.Reason);
            return Results.Unauthorized();
        }

        switch (evt)
        {
            case SessionStatusUpdatedEvent session:
                logger.LogInformation("Session {SessionId} ({VendorData}) is {Status}", session.SessionId, session.VendorData, session.Status);
                break;
            case TransactionStatusUpdatedEvent transaction:
                logger.LogInformation("Transaction {TxnId} is {Status}, score {Score}", transaction.TxnId, transaction.Status, transaction.Score);
                break;
            case TravelRuleStatusUpdatedEvent travelRule:
                logger.LogInformation("Travel Rule for {TxnId} is {Status}", travelRule.TxnId, travelRule.TravelRuleStatus);
                break;
            default:
                logger.LogInformation("Didit event {Type} ({EventId})", evt.WebhookType, evt.EventId);
                break;
        }

        // Answer quickly; do slow work in the background. Didit retries deliveries that fail.
        return Results.Ok();
    });
}

// Alert webhooks (team alerts) have their own secret and signature: the full whsec_ secret signs
// X-Timestamp + "." + the raw body bytes. Never verify them with DiditWebhooks.Verify.
var alertSecret = Environment.GetEnvironmentVariable("DIDIT_ALERT_SECRET");

if (!string.IsNullOrEmpty(alertSecret))
{
    app.MapPost("/webhooks/didit-alerts", async (HttpRequest request, ILogger<Program> logger) =>
    {
        // The signature covers these exact bytes, so read them without decoding.
        var body = await ReadBodyAsync(request);
        if (body is null)
        {
            return Results.StatusCode(StatusCodes.Status413PayloadTooLarge);
        }

        DiditAlert alert;
        try
        {
            alert = DiditWebhooks.VerifyAlert(body, name => request.Headers[name].FirstOrDefault(), alertSecret);
        }
        catch (WebhookVerificationException error)
        {
            // Answer 400: Didit marks a destination that answers 401, 403, 404 or 410 for reconnection.
            logger.LogWarning("Rejected a Didit alert: {Reason}", error.Reason);
            return Results.BadRequest();
        }

        // Retries carry the same AlertId: skip one you already handled.
        switch (alert)
        {
            case ServiceDegradedAlert outage:
                logger.LogWarning("{Service} is {Status} since {StartedAt}", outage.ServiceName, outage.Status, outage.StartedAt);
                break;
            case ServiceRecoveredAlert recovered:
                logger.LogInformation("{Service} recovered after {Minutes} minutes", recovered.ServiceName, recovered.DurationMinutes);
                break;
            case BillingAutorefillFailedAlert refill:
                logger.LogWarning("Auto-refill failed (paused: {Paused}): {Url}", refill.Paused, refill.Url);
                break;
            default:
                logger.LogInformation("Didit alert {Type} ({AlertId}): {Title}", alert.WebhookType, alert.AlertId, alert.Title);
                break;
        }

        // Answer within 5 seconds; do slow work in the background.
        return Results.NoContent();
    });
}

app.Run();

// Reads the raw request body, or returns null when it is larger than MaxBodyBytes.
async Task<byte[]?> ReadBodyAsync(HttpRequest request)
{
    if (request.ContentLength > MaxBodyBytes)
    {
        return null;
    }

    using var buffer = new MemoryStream();
    var chunk = new byte[16 * 1024];
    int read;
    while ((read = await request.Body.ReadAsync(chunk)) > 0)
    {
        if (buffer.Length + read > MaxBodyBytes)
        {
            return null;
        }

        buffer.Write(chunk, 0, read);
    }

    return buffer.ToArray();
}
