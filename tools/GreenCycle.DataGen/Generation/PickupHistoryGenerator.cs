using System.Globalization;
using System.Text;

using GreenCycle.DataGen.Options;

using Microsoft.Extensions.Options;

namespace GreenCycle.DataGen.Generation;

public sealed class PickupHistoryGenerator
{
    private readonly DataGenOptions _options;

    public PickupHistoryGenerator(IOptions<DataGenOptions> options)
    {
        _options = options.Value;
    }

    public void Generate(int seed, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);

        var rng = new Random(seed);
        var startDate = _options.StartDate;
        var endDate = startDate.AddYears(_options.Years);
        var totalDays = Math.Max(1, endDate.DayNumber - startDate.DayNumber);

        var zoneCount = Math.Max(1, _options.Zones);
        var householdsPerZone = Math.Max(1, _options.HouseholdsPerZone);
        var anomalyRate = Math.Clamp(_options.AnomalyRate, 0.0, 1.0);

        var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

        using var householdsWriter = new StreamWriter(Path.Combine(outputDirectory, "households.csv"), false, utf8NoBom);
        using var pickupsWriter = new StreamWriter(Path.Combine(outputDirectory, "pickups.csv"), false, utf8NoBom);
        using var weighingsWriter = new StreamWriter(Path.Combine(outputDirectory, "weighings.csv"), false, utf8NoBom);
        using var ledgerWriter = new StreamWriter(Path.Combine(outputDirectory, "ledger_entries.csv"), false, utf8NoBom);
        using var truthWriter = new StreamWriter(Path.Combine(outputDirectory, "weighing_anomalies_truth.csv"), false, utf8NoBom);

        householdsWriter.WriteLine("household_id,zone_id,cycle_weeks,base_kg");
        pickupsWriter.WriteLine("pickup_id,household_id,zone_id,scheduled_date,status");
        weighingsWriter.WriteLine("weighing_id,pickup_id,zone_id,timestamp_utc,weight_kg");
        ledgerWriter.WriteLine("entry_id,household_id,pickup_id,points,reason");
        truthWriter.WriteLine("weighing_id,zone_id,actual_kg,reported_kg,reason");

        var households = new List<HouseholdRecord>(zoneCount * householdsPerZone);
        var householdSeq = 1;

        for (var z = 1; z <= zoneCount; z++)
        {
            var zoneId = $"Z{z}";
            for (var h = 0; h < householdsPerZone; h++)
            {
                var householdId = $"H-{householdSeq:D5}";
                householdSeq++;

                var cycleWeeks = rng.Next(2, 7);
                var baseKg = Math.Round(2.0 + (rng.NextDouble() * 6.0), 2);

                households.Add(new HouseholdRecord(householdId, zoneId, cycleWeeks, baseKg));
                householdsWriter.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0},{1},{2},{3:F2}",
                    householdId,
                    zoneId,
                    cycleWeeks,
                    baseKg));
            }
        }

        var pickupSeq = 1;
        var weighingSeq = 1;
        var ledgerSeq = 1;

        foreach (var household in households)
        {
            var cycleDays = household.CycleWeeks * 7;
            var offsetDays = rng.Next(0, cycleDays);

            while (offsetDays < totalDays)
            {
                var pickupDate = startDate.AddDays(offsetDays);
                var pickupId = $"P-{pickupSeq:D6}";
                pickupSeq++;

                var seasonalFactor = SeasonalRules.SeasonFactor(pickupDate);
                var jitter = 0.85 + (rng.NextDouble() * 0.30);
                var actualKg = Math.Round(Math.Max(0.25, household.BaseKg * seasonalFactor * jitter), 2);

                var isCompleted = rng.NextDouble() < 0.94;
                var status = isCompleted ? "Completed" : "Missed";

                pickupsWriter.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0},{1},{2},{3:yyyy-MM-dd},{4}",
                    pickupId,
                    household.HouseholdId,
                    household.ZoneId,
                    pickupDate,
                    status));

                if (isCompleted)
                {
                    var weighingId = $"W-{weighingSeq:D6}";
                    weighingSeq++;

                    var hour = rng.Next(7, 19);
                    var minute = rng.Next(0, 60);
                    var timestampUtc = new DateTime(
                        pickupDate.Year,
                        pickupDate.Month,
                        pickupDate.Day,
                        hour,
                        minute,
                        0,
                        DateTimeKind.Utc);

                    var isAnomaly = rng.NextDouble() < anomalyRate;
                    var reportedKg = actualKg;

                    if (isAnomaly)
                    {
                        var multiplier = 2.5 + (rng.NextDouble() * 2.5);
                        reportedKg = Math.Round(actualKg * multiplier, 2);

                        truthWriter.WriteLine(string.Format(
                            CultureInfo.InvariantCulture,
                            "{0},{1},{2:F2},{3:F2},InflatedWeight",
                            weighingId,
                            household.ZoneId,
                            actualKg,
                            reportedKg));
                    }

                    weighingsWriter.WriteLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0},{1},{2},{3:yyyy-MM-dd'T'HH:mm:ss'Z'},{4:F2}",
                        weighingId,
                        pickupId,
                        household.ZoneId,
                        timestampUtc,
                        reportedKg));

                    var points = Math.Max(1, (int)Math.Round(actualKg * 10));
                    var entryId = $"L-{ledgerSeq:D6}";
                    ledgerSeq++;

                    ledgerWriter.WriteLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0},{1},{2},{3},PickupWeight",
                        entryId,
                        household.HouseholdId,
                        pickupId,
                        points));
                }

                offsetDays += cycleDays;
            }
        }
    }

    private sealed record HouseholdRecord(
        string HouseholdId,
        string ZoneId,
        int CycleWeeks,
        double BaseKg);
}