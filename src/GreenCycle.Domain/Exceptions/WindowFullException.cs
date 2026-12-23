using GreenCycle.Domain.ValueObjects;

namespace GreenCycle.Domain.Exceptions;

public sealed class WindowFullException : DomainException
{
    public Guid CollectorId { get; }
    public TimeWindow Window { get; }
    public int MaxStops { get; }

    public WindowFullException(Guid collectorId, TimeWindow window, int maxStops)
        : base($"Collector {collectorId} has reached max capacity ({maxStops}) for window {window.Start}-{window.End}.")
    {
        CollectorId = collectorId;
        Window = window;
        MaxStops = maxStops;
    }
}

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}