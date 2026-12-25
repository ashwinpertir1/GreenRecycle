using GreenCycle.Domain.Entities;
using GreenCycle.Domain.Enums;
using GreenCycle.Domain.Events;
using GreenCycle.Domain.Exceptions;
using GreenCycle.Domain.ValueObjects;

using Xunit;

namespace GreenCycle.UnitTests.Domain;

public sealed class PickupWorkflowTests
{
    [Fact]
    public void BookAndComplete_RaisesEventsAndCreditsHouseholdWallet()
    {
        var zoneId = Guid.NewGuid();
        var household = new Household(Guid.NewGuid(), "Meena", zoneId);
        var collector = new Collector(Guid.NewGuid(), "Raju", zoneId, maxStopsPerWindow: 2);
        var paper = new WasteCategory(Guid.NewGuid(), "Paper", 4m);
        var plastic = new WasteCategory(Guid.NewGuid(), "Plastic", 6m);

        var request = new PickupRequest(
            Guid.NewGuid(), household.Id, zoneId,
            new DateOnly(2026, 12, 24),
            new TimeWindow(new TimeOnly(9, 0), new TimeOnly(11, 0)));

        request.AddItem(paper, 5m);
        request.AddItem(plastic, 2m);
        request.Book(collector);

        Assert.Equal(PickupStatus.Booked, request.Status);
        Assert.Contains(request.DomainEvents, e => e is PickupBooked);

        request.Complete(household, collector);

        Assert.Equal(PickupStatus.Completed, request.Status);
        Assert.Equal(999, household.Wallet.Balance); // Intentional CI failure test (expected 32)
        Assert.Contains(request.DomainEvents, e => e is PickupCompleted);
    }

    [Fact]
    public void Book_WhenCollectorWindowFull_ThrowsWindowFullException()
    {
        var zoneId = Guid.NewGuid();
        var window = new TimeWindow(new TimeOnly(9, 0), new TimeOnly(11, 0));
        var date = new DateOnly(2026, 12, 24);
        var collector = new Collector(Guid.NewGuid(), "Raju", zoneId, maxStopsPerWindow: 1);
        var paper = new WasteCategory(Guid.NewGuid(), "Paper", 4m);

        var r1 = new PickupRequest(Guid.NewGuid(), Guid.NewGuid(), zoneId, date, window);
        r1.AddItem(paper, 1m);
        r1.Book(collector);

        var r2 = new PickupRequest(Guid.NewGuid(), Guid.NewGuid(), zoneId, date, window);
        r2.AddItem(paper, 1m);

        Assert.Throws<WindowFullException>(() => r2.Book(collector));
    }

    [Fact]
    public void Book_WhenNoItems_ThrowsInvalidOperationException()
    {
        var zoneId = Guid.NewGuid();
        var collector = new Collector(Guid.NewGuid(), "Raju", zoneId, maxStopsPerWindow: 2);
        var request = new PickupRequest(
            Guid.NewGuid(), Guid.NewGuid(), zoneId,
            new DateOnly(2026, 12, 24),
            new TimeWindow(new TimeOnly(9, 0), new TimeOnly(11, 0)));

        Assert.Throws<InvalidOperationException>(() => request.Book(collector));
    }

    [Fact]
    public void Book_WhenCollectorInDifferentZone_ThrowsInvalidOperationException()
    {
        var collector = new Collector(Guid.NewGuid(), "Raju", Guid.NewGuid(), maxStopsPerWindow: 2);
        var paper = new WasteCategory(Guid.NewGuid(), "Paper", 4m);
        var request = new PickupRequest(
            Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            new DateOnly(2026, 12, 24),
            new TimeWindow(new TimeOnly(9, 0), new TimeOnly(11, 0)));

        request.AddItem(paper, 2m);

        Assert.Throws<InvalidOperationException>(() => request.Book(collector));
    }

    [Fact]
    public void Complete_WhenNotBooked_ThrowsInvalidOperationException()
    {
        var zoneId = Guid.NewGuid();
        var household = new Household(Guid.NewGuid(), "Meena", zoneId);
        var request = new PickupRequest(
            Guid.NewGuid(), household.Id, zoneId,
            new DateOnly(2026, 12, 24),
            new TimeWindow(new TimeOnly(9, 0), new TimeOnly(11, 0)));

        Assert.Throws<InvalidOperationException>(() => request.Complete(household));
    }

    [Fact]
    public void Cancel_WhenBooked_ReleasesCollectorSlotForRebooking()
    {
        var zoneId = Guid.NewGuid();
        var window = new TimeWindow(new TimeOnly(9, 0), new TimeOnly(11, 0));
        var date = new DateOnly(2026, 12, 24);
        var collector = new Collector(Guid.NewGuid(), "Raju", zoneId, maxStopsPerWindow: 1);
        var paper = new WasteCategory(Guid.NewGuid(), "Paper", 4m);

        var r1 = new PickupRequest(Guid.NewGuid(), Guid.NewGuid(), zoneId, date, window);
        r1.AddItem(paper, 2m);
        r1.Book(collector);
        Assert.Equal(1, collector.CountStopsInWindow(date, window));

        r1.Cancel(collector);
        Assert.Equal(PickupStatus.Cancelled, r1.Status);
        Assert.Equal(0, collector.CountStopsInWindow(date, window));

        var r2 = new PickupRequest(Guid.NewGuid(), Guid.NewGuid(), zoneId, date, window);
        r2.AddItem(paper, 3m);
        r2.Book(collector); // succeeds only because r1 released the slot

        Assert.Equal(PickupStatus.Booked, r2.Status);
        Assert.Equal(1, collector.CountStopsInWindow(date, window));
    }
}