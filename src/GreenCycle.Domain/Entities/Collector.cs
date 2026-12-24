using GreenCycle.Domain.Common;
using GreenCycle.Domain.Exceptions;
using GreenCycle.Domain.ValueObjects;

namespace GreenCycle.Domain.Entities;

public sealed class Collector : Entity<Guid>
{
    public string Name { get; private set; }
    public Guid ZoneId { get; private set; }
    public int MaxStopsPerWindow { get; private set; }

    private readonly List<ScheduledStop> _scheduledStops = [];
    public IReadOnlyCollection<ScheduledStop> ScheduledStops => _scheduledStops.AsReadOnly();

    private Collector() { Name = string.Empty; }

    public Collector(Guid id, string name, Guid zoneId, int maxStopsPerWindow)
    {
        if (id == Guid.Empty) throw new ArgumentException("Id is required.", nameof(id));
        if (zoneId == Guid.Empty) throw new ArgumentException("ZoneId is required.", nameof(zoneId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.", nameof(name));
        if (maxStopsPerWindow <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxStopsPerWindow), "Max stops must be positive.");

        Id = id;
        Name = name.Trim();
        ZoneId = zoneId;
        MaxStopsPerWindow = maxStopsPerWindow;
    }

    public int CountStopsInWindow(DateOnly date, TimeWindow window) =>
        _scheduledStops.Count(s => s.Date == date && s.Window.Overlaps(window));

    public void ReserveStop(Guid pickupRequestId, DateOnly date, TimeWindow window)
    {
        if (_scheduledStops.Any(s => s.PickupRequestId == pickupRequestId))
            return;

        if (CountStopsInWindow(date, window) >= MaxStopsPerWindow)
            throw new WindowFullException(Id, window, MaxStopsPerWindow);

        _scheduledStops.Add(new ScheduledStop(pickupRequestId, date, window));
    }

    public void ReleaseStop(Guid pickupRequestId) =>
        _scheduledStops.RemoveAll(s => s.PickupRequestId == pickupRequestId);

    public sealed record ScheduledStop(Guid PickupRequestId, DateOnly Date, TimeWindow Window);
}