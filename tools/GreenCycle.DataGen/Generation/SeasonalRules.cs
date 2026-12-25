namespace GreenCycle.DataGen.Generation;

public static class SeasonalRules
{
    private static readonly HashSet<DateOnly> DiwaliSpikeDays =
    [
        // 2025 Diwali window
        new(2025, 10, 18), new(2025, 10, 19), new(2025, 10, 20),
        new(2025, 10, 21), new(2025, 10, 22), new(2025, 10, 23),
        // 2026 Diwali window
        new(2026, 11, 6), new(2026, 11, 7), new(2026, 11, 8),
        new(2026, 11, 9), new(2026, 11, 10), new(2026, 11, 11)
    ];

    public static double SeasonFactor(DateOnly day)
    {
        if (DiwaliSpikeDays.Contains(day))
            return 1.65; // Diwali clean-up spike

        if (day.Month is >= 7 and <= 9)
            return 0.78; // Monsoon dip

        return 1.0;
    }
}