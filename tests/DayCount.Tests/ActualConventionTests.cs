using DayCount;

namespace DayCount.Tests;

public class ActualConventionTests
{
    private static readonly DateOnly Jan15 = new(2007, 1, 15);
    private static readonly DateOnly Feb15 = new(2007, 2, 15);

    [Fact]
    public void Act360_divides_actual_days_by_360()
    {
        Assert.Equal(31, DayCounts.Actual360.DayCount(Jan15, Feb15));
        Assert.Equal(31m / 360m, DayCounts.Actual360.YearFraction(Jan15, Feb15));
    }

    [Fact]
    public void Act365Fixed_divides_actual_days_by_365()
    {
        Assert.Equal(31, DayCounts.Actual365Fixed.DayCount(Jan15, Feb15));
        Assert.Equal(31m / 365m, DayCounts.Actual365Fixed.YearFraction(Jan15, Feb15));
    }

    [Theory]
    [InlineData(2007)] // ordinary year
    [InlineData(2008)] // leap year
    [InlineData(2011)] // year before a leap year
    public void ActActIsda_full_calendar_year_is_exactly_one(int year)
    {
        var start = new DateOnly(year, 1, 1);
        var end = new DateOnly(year + 1, 1, 1);
        Assert.Equal(1m, DayCounts.ActualActualIsda.YearFraction(start, end));
    }

    [Fact]
    public void ActActIsda_same_year_uses_that_years_denominator()
    {
        // 60 days inside a single leap year over 366.
        var start = new DateOnly(2008, 1, 1);
        var end = new DateOnly(2008, 3, 1);
        Assert.Equal(60m / 366m, DayCounts.ActualActualIsda.YearFraction(start, end));
    }

    [Fact]
    public void Nl365_is_antisymmetric_across_a_leap_day()
    {
        var start = new DateOnly(2019, 6, 1);
        var end = new DateOnly(2020, 6, 1); // spans 29 Feb 2020
        Assert.Equal(365, DayCounts.Actual365NoLeap.DayCount(start, end)); // 366 actual minus one leap day
        Assert.Equal(-365, DayCounts.Actual365NoLeap.DayCount(end, start));
    }

    [Fact]
    public void ActActIsda_splits_period_by_year_denominator()
    {
        var start = new DateOnly(2007, 12, 1);
        var end = new DateOnly(2008, 2, 1);
        var expected = (31m / 365m) + (31m / 366m);
        Assert.Equal(expected, DayCounts.ActualActualIsda.YearFraction(start, end));
    }

    [Fact]
    public void Nl365_excludes_the_leap_day()
    {
        var start = new DateOnly(2008, 2, 1);
        var end = new DateOnly(2008, 3, 1);
        Assert.Equal(29, DayCounts.Actual365Fixed.DayCount(start, end));   // actual days
        Assert.Equal(28, DayCounts.Actual365NoLeap.DayCount(start, end));  // one leap day removed
        Assert.Equal(28m / 365m, DayCounts.Actual365NoLeap.YearFraction(start, end));
    }

    [Fact]
    public void Icma_regular_full_period_is_one_over_frequency()
    {
        var periodStart = new DateOnly(2007, 1, 15);
        var periodEnd = new DateOnly(2007, 7, 15);
        var period = new CouponPeriod(periodStart, periodEnd, 2);
        Assert.Equal(0.5m, DayCounts.ActualActualIcma.YearFraction(periodStart, periodEnd, period));
    }

    [Fact]
    public void Icma_without_period_throws()
    {
        Assert.Throws<ArgumentException>(() =>
            DayCounts.ActualActualIcma.YearFraction(Jan15, Feb15));
    }

    [Fact]
    public void OneOne_is_one_for_distinct_dates()
    {
        Assert.Equal(1m, DayCounts.OneOne.YearFraction(Jan15, Feb15));
        Assert.Equal(0m, DayCounts.OneOne.YearFraction(Jan15, Jan15));
    }
}
