namespace GreenCycle.DataGen.Generation;

public static class SeasonalRules
{
    private static readonly (DateOnly Start, DateOnly End)[] DiwaliWindows =
    [
        (new DateOnly(2024, 10, 28), new DateOnly(2024, 11, 5)),
        (new DateOnly(2025, 10, 17), new DateOnly(2025, 10, 25))
    ];

    public static double SeasonFactor(DateOnly day)
    {
        foreach (var (start, end) in DiwaliWindows)
        {
            if (day >= start && day <= end)
            {
                return 1.65;
            }
        }

        if (day.Month is 7 or 8)
        {
            return 0.78;
        }

        return 1.0;
    }
}