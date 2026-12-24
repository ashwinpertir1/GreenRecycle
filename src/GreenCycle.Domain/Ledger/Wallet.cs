using GreenCycle.Domain.Enums;
using GreenCycle.Domain.Exceptions;


namespace GreenCycle.Domain.Ledger;

public sealed class Wallet
{
    private readonly List<LedgerEntry> _entries = [];

    public Guid HouseholdId { get; }
    public IReadOnlyList<LedgerEntry> Entries => _entries.AsReadOnly();

    public Wallet(Guid householdId, IEnumerable<LedgerEntry>? initialEntries = null)
    {
        if (householdId == Guid.Empty)
            throw new ArgumentException("HouseholdId is required.", nameof(householdId));

        HouseholdId = householdId;

        if (initialEntries is not null)
        {
            foreach (var entry in initialEntries)
                Append(entry);
        }
    }

    // Derived strictly from ledger entries; no stored balance field.
    public int Balance => _entries.Sum(e => e.SignedPoints);

    public LedgerEntry Credit(int points, string reason, DateTimeOffset? atUtc = null)
    {
        var entry = LedgerEntry.Credit(HouseholdId, points, reason, atUtc);
        _entries.Add(entry);
        return entry;
    }

    public LedgerEntry Bonus(int points, string reason, DateTimeOffset? atUtc = null)
    {
        var entry = LedgerEntry.Bonus(HouseholdId, points, reason, atUtc);
        _entries.Add(entry);
        return entry;
    }

    public LedgerEntry Correct(int signedDelta, string reason, DateTimeOffset? atUtc = null)
    {
        var entry = LedgerEntry.Correction(HouseholdId, signedDelta, reason, atUtc);
        if (Balance + entry.SignedPoints < 0)
            throw new InsufficientPointsException(Balance, Math.Abs(entry.SignedPoints));

        _entries.Add(entry);
        return entry;
    }

    public LedgerEntry Redeem(int points, string reason, DateTimeOffset? atUtc = null)
    {
        if (points <= 0)
            throw new ArgumentOutOfRangeException(nameof(points), "Redemption points must be greater than zero.");

        var currentBalance = Balance;
        if (currentBalance < points)
            throw new InsufficientPointsException(currentBalance, points);

        var entry = LedgerEntry.Debit(HouseholdId, points, reason, atUtc);
        _entries.Add(entry);
        return entry;
    }

    private void Append(LedgerEntry entry)
    {
        if (entry.HouseholdId != HouseholdId)
            throw new InvalidOperationException("Ledger entry does not belong to this wallet's household.");

        _entries.Add(entry);
    }
}