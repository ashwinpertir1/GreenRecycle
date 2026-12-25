using System.Globalization;

using GreenCycle.DataGen.Generation;

namespace GreenCycle.DataGen.Reporting;

public static class LinqSummaryPrinter
{
    public static void Print(IReadOnlyList<WeighingRecord> records)
    {
        Console.WriteLine("=== LINQ Summary ===");
        Console.WriteLine($"Total weighings: {records.Count}");
        Console.WriteLine($"Planted anomalies: {records.Count(r => r.IsAnomaly)} ({100.0 * records.Count(r => r.IsAnomaly) / Math.Max(1, records.Count):F2}%)");

        var byZone = records
            .GroupBy(r => r.ZoneId)
            .OrderBy(g => g.Key)
            .Select(g => new
            {
                Zone = g.Key,
                Count = g.Count(),
                TotalKg = g.Sum(x => x.WeightKg),
                AvgKg = g.Average(x => x.WeightKg)
            });

        foreach (var z in byZone)
            Console.WriteLine($"  {z.Zone}: {z.Count} rows | {z.TotalKg:F1} kg | avg {z.AvgKg:F2} kg");

        var weeklyTop = records
            .GroupBy(r => (
                Zone: r.ZoneId,
                Year: ISOWeek.GetYear(r.Date.ToDateTime(TimeOnly.MinValue)),
                Week: ISOWeek.GetWeekOfYear(r.Date.ToDateTime(TimeOnly.MinValue))
            ))
            .Select(g => new { g.Key.Zone, g.Key.Year, g.Key.Week, Kg = g.Sum(x => x.WeightKg) })
            .OrderByDescending(x => x.Kg)
            .Take(5);

        Console.WriteLine("Top 5 zone-weeks (spike check):");
        foreach (var w in weeklyTop)
            Console.WriteLine($"  {w.Zone} {w.Year}-W{w.Week:00}: {w.Kg:F1} kg");
    }
}