using System.Globalization;

namespace GreenCycle.DataGen.Import;

public sealed record WeighingRecord(
    string WeighingId,
    string PickupId,
    string ZoneId,
    DateTime TimestampUtc,
    double WeightKg);

public sealed class CsvImporter
{
    public List<WeighingRecord> ImportWeighings(string csvPath)
    {
        var records = new List<WeighingRecord>();
        if (!File.Exists(csvPath))
        {
            Console.WriteLine($"[WARN] File not found: {csvPath}");
            return records;
        }

        var lineNumber = 0;
        var badCount = 0;

        foreach (var line in File.ReadLines(csvPath))
        {
            lineNumber++;
            if (lineNumber == 1 && line.StartsWith("weighing_id,", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(',');
            if (parts.Length != 5)
            {
                badCount++;
                Console.WriteLine($"[WARN] Line {lineNumber}: expected 5 columns, got {parts.Length}.");
                continue;
            }

            if (!DateTime.TryParse(
                    parts[3],
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                    out var timestampUtc))
            {
                badCount++;
                Console.WriteLine($"[WARN] Line {lineNumber}: invalid timestamp '{parts[3]}'.");
                continue;
            }

            if (!double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out var weightKg) || weightKg <= 0)
            {
                badCount++;
                Console.WriteLine($"[WARN] Line {lineNumber}: invalid weight '{parts[4]}'.");
                continue;
            }

            records.Add(new WeighingRecord(parts[0], parts[1], parts[2], timestampUtc, weightKg));
        }

        Console.WriteLine($"Imported {records.Count} valid weighings, bad={badCount}.");
        return records;
    }
}