namespace GreenCycle.DataGen.Options;

public sealed class DataGenOptions
{
    public const string SectionName = "DataGen";

    public DateOnly StartDate { get; set; } = new DateOnly(2024, 1, 1);
    public int Zones { get; set; } = 5;
    public int Years { get; set; } = 2;
    public int HouseholdsPerZone { get; set; } = 100;
    public double AnomalyRate { get; set; } = 0.01;
    public string ItemsCsvPath { get; set; } = "data/items.csv";
}