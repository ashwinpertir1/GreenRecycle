using GreenCycle.DataGen.Generation;
using GreenCycle.DataGen.Options;

using Xunit;

namespace GreenCycle.DataGen.Tests;

public sealed class PickupHistoryDeterminismTests
{
    [Fact]
    public void Generate_WithSameSeed_ProducesIdenticalRows()
    {
        var tempA = Path.Combine(Path.GetTempPath(), $"gc-datagen-a-{Guid.NewGuid():N}");
        var tempB = Path.Combine(Path.GetTempPath(), $"gc-datagen-b-{Guid.NewGuid():N}");

        try
        {
            var options = Microsoft.Extensions.Options.Options.Create(new DataGenOptions
            {
                StartDate = new DateOnly(2024, 1, 1),
                Zones = 2,
                Years = 1,
                HouseholdsPerZone = 10,
                AnomalyRate = 0.05
            });

            var generator = new PickupHistoryGenerator(options);

            generator.Generate(seed: 42, outputDirectory: tempA);
            generator.Generate(seed: 42, outputDirectory: tempB);

            var weighingsA = File.ReadAllText(Path.Combine(tempA, "weighings.csv"));
            var weighingsB = File.ReadAllText(Path.Combine(tempB, "weighings.csv"));

            Assert.Equal(weighingsA, weighingsB);
        }
        finally
        {
            if (Directory.Exists(tempA))
            {
                Directory.Delete(tempA, recursive: true);
            }

            if (Directory.Exists(tempB))
            {
                Directory.Delete(tempB, recursive: true);
            }
        }
    }
}