namespace GreenCycle.Domain.Common;

public static class PointsPolicy
{
    public static int CalculatePoints(decimal weightKg, decimal pointsPerKg)
    {
        if (weightKg <= 0m)
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Weight must be greater than zero.");

        if (pointsPerKg < 0m)
            throw new ArgumentOutOfRangeException(nameof(pointsPerKg), "Rate cannot be negative.");

        return (int)Math.Round(weightKg * pointsPerKg, 0, MidpointRounding.AwayFromZero);
    }
}