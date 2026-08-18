using DayCount;

namespace DayCount.Tests;

public class InvariantTests
{
    private static readonly DateOnly A = new(2007, 3, 10);
    private static readonly DateOnly B = new(2009, 11, 27);

    // ICMA needs a coupon period; every other convention ignores it.
    private static readonly CouponPeriod Period = new(new DateOnly(2006, 1, 1), new DateOnly(2011, 1, 1), 1);

    public static TheoryData<string> ConventionNames()
    {
        var data = new TheoryData<string>();
        foreach (var convention in DayCounts.All)
        {
            data.Add(convention.Name);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(ConventionNames))]
    public void YearFraction_is_antisymmetric(string name)
    {
        var convention = DayCounts.Parse(name);
        Assert.Equal(convention.YearFraction(A, B, Period), -convention.YearFraction(B, A, Period));
    }

    [Theory]
    [MemberData(nameof(ConventionNames))]
    public void Equal_dates_are_zero(string name)
    {
        var convention = DayCounts.Parse(name);
        Assert.Equal(0m, convention.YearFraction(A, A, Period));
        Assert.Equal(0, convention.DayCount(A, A));
    }

    [Theory]
    [MemberData(nameof(ConventionNames))]
    public void DayCount_is_antisymmetric(string name)
    {
        var convention = DayCounts.Parse(name);
        Assert.Equal(convention.DayCount(A, B), -convention.DayCount(B, A));
    }

    [Theory]
    [InlineData("ACT/360")]
    [InlineData("ACT/365F")]
    [InlineData("ACT/ACT ISDA")]
    public void Actual_daycounts_are_additive_across_a_midpoint(string name)
    {
        // Day counts are integers and partition exactly. (Year fractions are additive only in
        // exact arithmetic; dividing each part by the denominator introduces a decimal ULP, so
        // the exact invariant lives on the day count.)
        var convention = DayCounts.Parse(name);
        var mid = new DateOnly(2008, 6, 30);
        var whole = convention.DayCount(A, B);
        var split = convention.DayCount(A, mid) + convention.DayCount(mid, B);
        Assert.Equal(whole, split);
    }

    [Fact]
    public void Thirty360_is_not_additive_across_a_month_boundary()
    {
        // The 30/360 family intentionally breaks additivity around the 31st; assert the
        // difference is real so a future "fix" that makes it additive is caught.
        var start = new DateOnly(2007, 1, 15);
        var mid = new DateOnly(2007, 1, 31);
        var end = new DateOnly(2007, 2, 28);
        var whole = DayCounts.Thirty360.DayCount(start, end);              // 43
        var split = DayCounts.Thirty360.DayCount(start, mid) + DayCounts.Thirty360.DayCount(mid, end); // 16 + 28
        Assert.NotEqual(whole, split);
    }
}
