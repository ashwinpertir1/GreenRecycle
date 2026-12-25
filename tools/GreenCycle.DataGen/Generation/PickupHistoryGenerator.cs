using System.Globalization;
using System.Text;

using GreenCycle.DataGen.Options;

namespace GreenCycle.DataGen.Generation;

public sealed record WeighingRecord(
    string WeighingId,
    string PickupId,
    string ZoneId,
    DateOnly Date,
    double WeightKg,
    bool IsAnomaly);

public sealed class PickupHistoryGenerator
{
    public IReadOnlyList<WeighingRecord> Generate(int seed, string outputDir, DataGenOptions options)
    {
        Directory.CreateDirectory(outputDir);
        var rng = new Random(seed);

        var startDate = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddYears(-options.Years));
        var endDate = DateOnly.FromDateTime(DateTime.UtcNow.Date);

        using var householdsOut = new StreamWriter(Path.Combine(outputDir, "households.csv"), false, Encoding.UTF8);
        using var pickupsOut = new StreamWriter(Path.Combine(outputDir, "pickups.csv"), false, Encoding.UTF8);
        using var weighingsOut = new StreamWriter(Path.Combine(outputDir, "weighings.csv"), false, Encoding.UTF8);
        using var ledgerOut = new StreamWriter(Path.Combine(outputDir, "ledger_entries.csv"), false, Encoding.UTF8);
        using var truthOut = new StreamWriter(Path.Combine(outputDir, "weighing_anomalies_truth.csv"), false, Encoding.UTF8);

        householdsOut.WriteLine("HouseholdId,ZoneId,CycleWeeks");
        pickupsOut.WriteLine("PickupId,HouseholdId,ZoneId,ScheduledDate,Status");
        weighingsOut.WriteLine("WeighingId,PickupId,ZoneId,RecordedAt,WeightKg");
        ledgerOut.WriteLine("LedgerId,HouseholdId,ZoneId,Date,PointsDelta");
        truthOut.WriteLine("WeighingId,ZoneId,ActualKg,ReportedKg,Reason");

        var weighings = new List<WeighingRecord>();
        int pickupSeq = 1;
        int weighingSeq = 1;
        int ledgerSeq = 1;

        for (int z = 1; z <= options.Zones; z++)
        {
            var zoneId = $"Z{z}";
            for (int h = 1; h <= options.HouseholdsPerZone; h++)
            {
                var householdId = $"H-{z}-{h:000}";
                int cycleWeeks = rng.Next(2, 7); // 2 to 6 weeks
                householdsOut.WriteLine($"{householdId},{zoneId},{cycleWeeks}");

                var current = startDate.AddDays(rng.Next(0, cycleWeeks * 7));
                while (current <= endDate)
                {
                    var pickupId = $"P-{pickupSeq++:000000}";
                    pickupsOut.WriteLine($"{pickupId},{householdId},{zoneId},{current:yyyy-MM-dd},Completed");

                    double baseKg = 2.0 + rng.NextDouble() * 5.0;
                    double season = SeasonalRules.SeasonFactor(current);
                    double noise = 1.0 + (rng.NextDouble() - 0.5) * 0.2;
                    double actualKg = Math.Round(Math.Max(0.3, baseKg * season * noise), 2);

                    bool isAnomaly = rng.NextDouble() < options.AnomalyRate;
                    double reportedKg = actualKg;

                    var weighingId = $"W-{weighingSeq++:000000}";
                    if (isAnomaly)
                    {
                        double inflation = 2.5 + rng.NextDouble() * 2.5; // 2.5x to 5.0x
                        reportedKg = Math.Round(actualKg * inflation, 2);
                        truthOut.WriteLine(string.Create(CultureInfo.InvariantCulture,
                            $"{weighingId},{zoneId},{actualKg:F2},{reportedKg:F2},InflatedWeight"));
                    }

                    weighingsOut.WriteLine(string.Create(CultureInfo.InvariantCulture,
                        $"{weighingId},{pickupId},{zoneId},{current:yyyy-MM-dd}T09:00:00Z,{reportedKg:F2}"));

                    int points = (int)Math.Round(actualKg * 10);
                    ledgerOut.WriteLine($"L-{ledgerSeq++:000000},{householdId},{zoneId},{current:yyyy-MM-dd},{points}");

                    weighings.Add(new WeighingRecord(weighingId, pickupId, zoneId, current, reportedKg, isAnomaly));

                    int jitterDays = rng.Next(-2, 3);
                    current = current.AddDays(cycleWeeks * 7 + jitterDays);
                }
            }
        }

        return weighings;
    }
}