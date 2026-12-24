using GreenCycle.Domain.Common;
using GreenCycle.Domain.Entities;
using GreenCycle.Domain.Exceptions;
using GreenCycle.Domain.Ledger;
using GreenCycle.Domain.ValueObjects;

using Xunit;

namespace GreenCycle.UnitTests.Domain;

public sealed class WalletAndLedgerTests
{
    [Theory]
    [InlineData(5, 4, 2, 6, 32)]
    [InlineData(1.25, 4, 0, 6, 5)]
    [InlineData(0.33, 10, 0, 0, 3)]
    public void PointsPolicy_CalculatesExpectedPoints(
        decimal paperKg, decimal paperRate, decimal plasticKg, decimal plasticRate, int expected)
    {
        var pts = PointsPolicy.CalculatePoints(paperKg, paperRate)
                  + (plasticKg > 0 ? PointsPolicy.CalculatePoints(plasticKg, plasticRate) : 0);

        Assert.Equal(expected, pts);
    }

    [Fact]
    public void PointsPolicy_WhenWeightNonPositive_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            PointsPolicy.CalculatePoints(0m, 4m));
    }

    [Fact]
    public void Wallet_MeenaExample_Credits32AndThrowsOn50Redeem()
    {
        var householdId = Guid.NewGuid();
        var paper = new WasteCategory(Guid.NewGuid(), "Paper", 4m);
        var plastic = new WasteCategory(Guid.NewGuid(), "Plastic", 6m);

        var pickup = new PickupRequest(
            Guid.NewGuid(),
            householdId,
            Guid.NewGuid(),
            DateOnly.FromDateTime(DateTime.UtcNow),
            new TimeWindow(new TimeOnly(9, 0), new TimeOnly(11, 0)));

        pickup.AddItem(paper, 5m);
        pickup.AddItem(plastic, 2m);

        var wallet = new Wallet(householdId);
        wallet.Credit(pickup.Items.Sum(i => i.EstimatedPoints()), "Pickup completed");

        Assert.Equal(32, wallet.Balance);

        var ex = Assert.Throws<InsufficientPointsException>(() =>
        {
            wallet.Redeem(50, "Reward redemption");
        });
        Assert.Equal(32, ex.AvailablePoints);
        Assert.Equal(50, ex.RequestedPoints);
    }

    [Theory]
    [InlineData(100, 40, 20, 80)]
    [InlineData(50, 0, -10, 40)]
    public void Wallet_BalanceIsDerivedFromEntries(int credit, int debit, int correction, int expectedBalance)
    {
        var wallet = new Wallet(Guid.NewGuid());
        wallet.Credit(credit, "Credit");
        if (debit > 0) wallet.Redeem(debit, "Debit");
        if (correction != 0) wallet.Correct(correction, "Correction");

        Assert.Equal(expectedBalance, wallet.Balance);
    }
}