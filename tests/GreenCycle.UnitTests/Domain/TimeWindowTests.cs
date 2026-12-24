using GreenCycle.Domain.ValueObjects;

using Xunit;

namespace GreenCycle.UnitTests.Domain;

public sealed class TimeWindowTests
{
    [Theory]
    [InlineData(8, 0, 10, 0, 9, 0, 11, 0, true)]  // overlapping
    [InlineData(8, 0, 10, 0, 10, 0, 12, 0, false)] // adjacent, not overlapping
    [InlineData(8, 0, 12, 0, 9, 0, 10, 0, true)]  // contained
    [InlineData(14, 0, 16, 0, 8, 0, 10, 0, false)] // disjoint
    public void Overlaps_WhenComparingWindows_ReturnsExpectedResult(
        int s1, int sm1, int e1, int em1,
        int s2, int sm2, int e2, int em2,
        bool expected)
    {
        var a = new TimeWindow(new TimeOnly(s1, sm1), new TimeOnly(e1, em1));
        var b = new TimeWindow(new TimeOnly(s2, sm2), new TimeOnly(e2, em2));

        Assert.Equal(expected, a.Overlaps(b));
        Assert.Equal(expected, b.Overlaps(a));
    }

    [Fact]
    public void Constructor_WhenEndBeforeOrEqualStart_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new TimeWindow(new TimeOnly(10, 0), new TimeOnly(10, 0)));
    }
}