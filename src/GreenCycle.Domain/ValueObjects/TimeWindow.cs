namespace GreenCycle.Domain.ValueObjects;

public readonly record struct TimeWindow
{
    public TimeOnly Start { get; }
    public TimeOnly End { get; }

    public TimeWindow(TimeOnly start, TimeOnly end)
    {
        if (end <= start)
            throw new ArgumentException("TimeWindow End must be later than Start.", nameof(end));

        Start = start;
        End = end;
    }

    public bool Overlaps(TimeWindow other) =>
        Start < other.End && other.Start < End;

    public bool Contains(TimeOnly time) =>
        time >= Start && time <= End;
}