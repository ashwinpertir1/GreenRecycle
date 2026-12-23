
using GreenCycle.Domain.Common;
using GreenCycle.Domain.Ledger;

namespace GreenCycle.Domain.Entities;

public sealed class Household : Entity<Guid>
{
    public string Name { get; private set; }
    public Guid ZoneId { get; private set; }
    public Wallet Wallet { get; }

    private Household() { Name = string.Empty; Wallet = null!; }

    public Household(Guid id, string name, Guid zoneId, IEnumerable<LedgerEntry>? initialEntries = null)
    {
        if (id == Guid.Empty) throw new ArgumentException("Id is required.", nameof(id));
        if (zoneId == Guid.Empty) throw new ArgumentException("ZoneId is required.", nameof(zoneId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Household name is required.", nameof(name));

        Id = id;
        Name = name.Trim();
        ZoneId = zoneId;
        Wallet = new Wallet(id, initialEntries);
    }

    public void MoveToZone(Guid newZoneId)
    {
        if (newZoneId == Guid.Empty) throw new ArgumentException("ZoneId is required.", nameof(newZoneId));
        ZoneId = newZoneId;
    }
}