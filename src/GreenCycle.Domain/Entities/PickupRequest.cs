using GreenCycle.Domain.Common;
using GreenCycle.Domain.Enums;
using GreenCycle.Domain.Events;
using GreenCycle.Domain.ValueObjects;

namespace GreenCycle.Domain.Entities;

public sealed class PickupRequest : Entity<Guid>
{
    public Guid HouseholdId { get; private set; }
    public Guid ZoneId { get; private set; }
    public Guid? CollectorId { get; private set; }
    public DateOnly PickupDate { get; private set; }
    public TimeWindow Window { get; private set; }
    public PickupStatus Status { get; private set; }

    private readonly List<PickupItem> _items = [];
    public IReadOnlyCollection<PickupItem> Items => _items.AsReadOnly();

    private PickupRequest() { }

    public PickupRequest(Guid id, Guid householdId, Guid zoneId, DateOnly pickupDate, TimeWindow window)
    {
        if (id == Guid.Empty) throw new ArgumentException("Id is required.", nameof(id));
        if (householdId == Guid.Empty) throw new ArgumentException("HouseholdId is required.", nameof(householdId));
        if (zoneId == Guid.Empty) throw new ArgumentException("ZoneId is required.", nameof(zoneId));

        Id = id;
        HouseholdId = householdId;
        ZoneId = zoneId;
        PickupDate = pickupDate;
        Window = window;
        Status = PickupStatus.Pending;
    }

    public void AddItem(WasteCategory category, decimal weightKg)
    {
        EnsureMutable();
        _items.Add(new PickupItem(Guid.NewGuid(), category, weightKg));
    }

    public void Book(Collector collector, DateTimeOffset? nowUtc = null)
    {
        ArgumentNullException.ThrowIfNull(collector);

        if (Status != PickupStatus.Pending)
            throw new InvalidOperationException($"Cannot book pickup in status {Status}.");

        if (collector.ZoneId != ZoneId)
            throw new InvalidOperationException("Collector is not assigned to this pickup's zone.");

        if (_items.Count == 0)
            throw new InvalidOperationException("Cannot book a pickup with no items.");

        collector.ReserveStop(Id, PickupDate, Window);

        CollectorId = collector.Id;
        Status = PickupStatus.Booked;
        Raise(new PickupBooked(Id, HouseholdId, collector.Id, ZoneId, PickupDate, Window, nowUtc ?? DateTimeOffset.UtcNow));
    }

    public void Complete(Household household, Collector? collector = null, DateTimeOffset? nowUtc = null)
    {
        ArgumentNullException.ThrowIfNull(household);

        if (household.Id != HouseholdId)
            throw new InvalidOperationException("Household does not match pickup request.");

        if (Status != PickupStatus.Booked)
            throw new InvalidOperationException($"Cannot complete pickup in status {Status}.");

        var totalPoints = _items.Sum(i => i.EstimatedPoints());
        household.Wallet.Credit(totalPoints, $"Pickup {Id} completed", nowUtc);

        collector?.ReleaseStop(Id);
        Status = PickupStatus.Completed;
        Raise(new PickupCompleted(Id, HouseholdId, CollectorId!.Value, totalPoints, nowUtc ?? DateTimeOffset.UtcNow));
    }

    public void Cancel(Collector? collector = null)
    {
        if (Status == PickupStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed pickup.");

        if (Status == PickupStatus.Cancelled)
            return;

        collector?.ReleaseStop(Id);
        Status = PickupStatus.Cancelled;
    }

    private void EnsureMutable()
    {
        if (Status is PickupStatus.Completed or PickupStatus.Cancelled)
            throw new InvalidOperationException($"Cannot modify pickup items in status {Status}.");
    }
}