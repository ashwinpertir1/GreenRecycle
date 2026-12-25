using System.Globalization;

using GreenCycle.DataGen.Import;

namespace GreenCycle.DataGen.Reporting;

public sealed class LinqSummaryPrinter
{
    public void Print(string outputDirectory)
    {
        var weighingsPath = Path.Combine(outputDirectory, "weighings.csv");
        var truthPath = Path.Combine(outputDirectory, "weighing_anomalies_truth.csv");

        var importer = new CsvImporter();
        var records = importer.ImportWeighings(weighingsPath);

        var truthIds = new HashSet<string>(StringComparer.Ordinal);
        if (File.Exists(truthPath))
        {
            foreach (var line in File.ReadLines(truthPath).Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var id = line.Split(',')[0];
                if (!string.IsNullOrWhiteSpace(id))
                {
                    truthIds.Add(id);
                }
            }
        }

        var zoneGroups = records
            .GroupBy(r => r.ZoneId)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToList();

        var anomalyCount = records.Count(r => truthIds.Contains(r.WeighingId));
        var anomalyPct = records.Count == 0 ? 0.0 : (anomalyCount * 100.0) / records.Count;

        Console.WriteLine($"Summary: zones={zoneGroups.Count}, weighings={records.Count}, anomalies={anomalyCount} ({anomalyPct:F2}%)");
        foreach (var group in zoneGroups)
        {
            var totalKg = group.Sum(r => r.WeightKg);
            var avgKg = group.Average(r => r.WeightKg);
            Console.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                "  {0}: count={1}, total_kg={2:F2}, avg_kg={3:F2}",
                group.Key,
                group.Count(),
                totalKg,
                avgKg));
        }

        var topWeeks = records
            .GroupBy(r => (
                Zone: r.ZoneId,
                Year: ISOWeek.GetYear(r.TimestampUtc),
                Week: ISOWeek.GetWeekOfYear(r.TimestampUtc)))
            .Select(g => new { g.Key.Zone, g.Key.Year, g.Key.Week, TotalKg = g.Sum(x => x.WeightKg) })
            .OrderByDescending(x => x.TotalKg)
            .Take(5);

        Console.WriteLine("Top 5 zone-weeks by kg:");
        foreach (var item in topWeeks)
        {
            Console.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                "  {0} {1}-W{2:D2}: {3:F2} kg",
                item.Zone,
                item.Year,
                item.Week,
                item.TotalKg));
        }
    }
}