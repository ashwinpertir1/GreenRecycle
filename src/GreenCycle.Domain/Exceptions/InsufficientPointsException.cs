
using GreenCycle.Domain.ValueObjects;
namespace GreenCycle.Domain.Exceptions;

public sealed class InsufficientPointsException : DomainException
{
    public int AvailablePoints { get; }
    public int RequestedPoints { get; }

    public InsufficientPointsException(int availablePoints, int requestedPoints)
        : base($"Insufficient points: available {availablePoints}, requested {requestedPoints}.")
    {
        AvailablePoints = availablePoints;
        RequestedPoints = requestedPoints;
    }
}