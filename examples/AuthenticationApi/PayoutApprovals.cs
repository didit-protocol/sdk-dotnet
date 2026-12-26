using System.Collections.Concurrent;
using Didit;

internal sealed class PayoutApprovals
{
    // In production, store the step-up id with the payout under a unique constraint.
    private readonly ConcurrentDictionary<string, bool> _used = new();

    internal bool TryUse(AuthStepUp result, string amount) =>
        result.IsApproved && result.Rule is "payout" or "device" && result.Currency == "EUR"
        && result.Amount == amount
        && !string.IsNullOrWhiteSpace(result.Id) && _used.TryAdd(result.Id, true);
}
