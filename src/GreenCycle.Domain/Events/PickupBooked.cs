using GreenCycle.Domain.Common;
using GreenCycle.Domain.ValueObjects;

namespace GreenCycle.Domain.Events;

public sealed record PickupBooked(
    Guid PickupRequestId,
    Guid HouseholdId,
    Guid CollectorId,
    Guid ZoneId,
    DateOnly PickupDate,
    TimeWindow Window,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);