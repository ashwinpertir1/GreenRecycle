using GreenCycle.Domain.Common;

namespace GreenCycle.Domain.Entities;

public sealed class PickupItem : Entity<Guid>
{
    public Guid CategoryId { get; private set; }
    public string CategoryName { get; private set; }
    public decimal WeightKg { get; private set; }
    public decimal PointsPerKgSnapshot { get; private set; }

    private PickupItem() { CategoryName = string.Empty; }

    public PickupItem(Guid id, WasteCategory category, decimal weightKg)
    {
        ArgumentNullException.ThrowIfNull(category);
        if (id == Guid.Empty) throw new ArgumentException("Id is required.", nameof(id));
        if (!category.IsActive) throw new InvalidOperationException($"Category '{category.Name}' is inactive.");
        if (weightKg <= 0m) throw new ArgumentOutOfRangeException(nameof(weightKg), "Weight must be positive.");

        Id = id;
        CategoryId = category.Id;
        CategoryName = category.Name;
        WeightKg = decimal.Round(weightKg, 3, MidpointRounding.AwayFromZero);
        PointsPerKgSnapshot = category.PointsPerKg;
    }

    public int EstimatedPoints() => PointsPolicy.CalculatePoints(WeightKg, PointsPerKgSnapshot);
}