using GreenCycle.Domain.Enums;

namespace GreenCycle.Domain.Ledger;

public sealed record LedgerEntry(
    Guid Id,
    Guid HouseholdId,
    LedgerEntryType Type,
    int SignedPoints,
    string Reason,
    DateTimeOffset CreatedAtUtc)
{
    public static LedgerEntry Credit(Guid householdId, int points, string reason, DateTimeOffset? atUtc = null) =>
        Create(householdId, LedgerEntryType.Credit, RequirePositive(points), reason, atUtc);

    public static LedgerEntry Bonus(Guid householdId, int points, string reason, DateTimeOffset? atUtc = null) =>
        Create(householdId, LedgerEntryType.Bonus, RequirePositive(points), reason, atUtc);

    public static LedgerEntry Debit(Guid householdId, int points, string reason, DateTimeOffset? atUtc = null) =>
        Create(householdId, LedgerEntryType.Debit, -RequirePositive(points), reason, atUtc);

    public static LedgerEntry Correction(Guid householdId, int signedDelta, string reason, DateTimeOffset? atUtc = null)
    {
        if (signedDelta == 0)
            throw new ArgumentException("Correction delta cannot be zero.", nameof(signedDelta));

        return Create(householdId, LedgerEntryType.Correction, signedDelta, reason, atUtc);
    }

    private static LedgerEntry Create(
        Guid householdId,
        LedgerEntryType type,
        int signedPoints,
        string reason,
        DateTimeOffset? atUtc)
    {
        if (householdId == Guid.Empty)
            throw new ArgumentException("HouseholdId is required.", nameof(householdId));

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason is required.", nameof(reason));

        return new LedgerEntry(
            Guid.NewGuid(),
            householdId,
            type,
            signedPoints,
            reason.Trim(),
            atUtc ?? DateTimeOffset.UtcNow);
    }

    private static int RequirePositive(int points) =>
        points <= 0
            ? throw new ArgumentOutOfRangeException(nameof(points), "Points must be greater than zero.")
            : points;
}