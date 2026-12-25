namespace GreenCycle.DataGen.Options;

public sealed class DataGenOptions
{
    public const string SectionName = "DataGen";

    public int Zones { get; init; } = 5;
    public int Years { get; init; } = 2;
    public int HouseholdsPerZone { get; init; } = 100;
    public double AnomalyRate { get; init; } = 0.01;
    public string ItemsCsvPath { get; init; } = "data/items.csv";
}