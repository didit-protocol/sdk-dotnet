using System.Collections.Concurrent;
using System.Globalization;
using System.Text.RegularExpressions;
using Didit;

internal sealed class PayoutApprovals
{
    // In production, store the step-up id with the payout under a unique constraint.
    private readonly ConcurrentDictionary<string, bool> _used = new();

    internal bool TryUse(AuthStepUp result, string amount) =>
        result.IsApproved && result.Rule is "payout" or "device" && result.Currency == "EUR"
        && ParseAmount(amount) is decimal requested && ParseAmount(result.Amount) == requested
        && !string.IsNullOrWhiteSpace(result.Id) && _used.TryAdd(result.Id, true);

    // Match the issuer's 18 digits and two decimal places before parsing so no amount is rounded.
    private static decimal? ParseAmount(string? value) =>
        value is not null && Regex.IsMatch(value, @"\A[0-9]{1,16}(?:\.[0-9]{1,2})?\z")
            ? decimal.Parse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture)
            : null;
}
