namespace GreenCycle.Domain.Common;


public abstract record DomainEvent(DateTimeOffset OccurredAtUtc);