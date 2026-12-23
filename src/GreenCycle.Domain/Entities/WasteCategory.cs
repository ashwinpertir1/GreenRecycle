using GreenCycle.Domain.Common;

namespace GreenCycle.Domain.Entities;

public sealed class WasteCategory : Entity<Guid>
{
    public string Name { get; private set; }
    public decimal PointsPerKg { get; private set; }
    public bool IsActive { get; private set; }

    private WasteCategory() { Name = string.Empty; }

    public WasteCategory(Guid id, string name, decimal pointsPerKg, bool isActive = true)
    {
        if (id == Guid.Empty) throw new ArgumentException("Id is required.", nameof(id));
        Id = id;
        Name = string.Empty;
        Rename(name);
        UpdateRate(pointsPerKg);
        IsActive = isActive;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.", nameof(name));
        Name = name.Trim();
    }

    public void UpdateRate(decimal pointsPerKg)
    {
        if (pointsPerKg < 0m)
            throw new ArgumentOutOfRangeException(nameof(pointsPerKg), "Points per kg cannot be negative.");
        PointsPerKg = pointsPerKg;
    }

    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;
}