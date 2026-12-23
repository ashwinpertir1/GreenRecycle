using GreenCycle.Domain.Common;
using GreenCycle.Domain.ValueObjects;

namespace GreenCycle.Domain.Events;

public sealed record PickupCompleted(
    Guid PickupRequestId,
    Guid HouseholdId,
    Guid CollectorId,
    int PointsAwarded,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);