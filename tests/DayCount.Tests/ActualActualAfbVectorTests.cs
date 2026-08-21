using DayCount;

namespace DayCount.Tests;

/// <summary>
/// Worked-example vectors for Actual/Actual AFB ("count whole years back from the end"). Each row is
/// derived directly from the AFB rule: whole years are stripped from the end date backwards, then the
/// remaining stub is stub-days over 366 (if the stub spans a 29 February) or 365.
/// </summary>
public class ActualActualAfbVectorTests
{
    [Fact]
    public void Afb_short_stub_spanning_a_leap_day_uses_366()
    {
        // 2003-11-01 to 2004-05-01: no whole year (2003-05-01 precedes the start), 182-day stub that
        // spans 29 Feb 2004, so 182/366. (AFB standard semi-annual worked example.)
        var start = new DateOnly(2003, 11, 1);
        var end = new DateOnly(2004, 5, 1);

        Assert.Equal(182, DayCounts.ActualActualAfb.DayCount(start, end));
        Assert.Equal(182m / 366m, DayCounts.ActualActualAfb.YearFraction(start, end));
    }

    [Fact]
    public void Afb_short_stub_without_a_leap_day_uses_365()
    {
        // 1999-02-01 to 1999-07-01: no whole year, 150-day stub, no 29 Feb, so 150/365.
        var start = new DateOnly(1999, 2, 1);
        var end = new DateOnly(1999, 7, 1);

        Assert.Equal(150, DayCounts.ActualActualAfb.DayCount(start, end));
        Assert.Equal(150m / 365m, DayCounts.ActualActualAfb.YearFraction(start, end));
    }

    [Fact]
    public void Afb_multi_year_leap_span_counts_whole_years_to_a_zero_stub()
    {
        // 2004-02-28 to 2008-02-28: counting years back lands 2007/2006/2005/2004-02-28, all >= start,
        // so four whole years with a zero-day stub, giving exactly 4. The actual day count is 1461
        // (four years including 29 Feb 2004).
        var start = new DateOnly(2004, 2, 28);
        var end = new DateOnly(2008, 2, 28);

        Assert.Equal(1461, DayCounts.ActualActualAfb.DayCount(start, end));
        Assert.Equal(4m, DayCounts.ActualActualAfb.YearFraction(start, end));
    }

    [Fact]
    public void Afb_exact_whole_year_across_a_leap_day_is_one()
    {
        // 2003-11-01 to 2004-11-01: one whole year back to the start, zero stub, so exactly 1, even
        // though the actual day count is 366 (the year contains 29 Feb 2004).
        var start = new DateOnly(2003, 11, 1);
        var end = new DateOnly(2004, 11, 1);

        Assert.Equal(366, DayCounts.ActualActualAfb.DayCount(start, end));
        Assert.Equal(1m, DayCounts.ActualActualAfb.YearFraction(start, end));
    }

    [Fact]
    public void Afb_reversed_dates_are_negated()
    {
        var start = new DateOnly(2003, 11, 1);
        var end = new DateOnly(2004, 5, 1);

        Assert.Equal(-(182m / 366m), DayCounts.ActualActualAfb.YearFraction(end, start));
        Assert.Equal(0m, DayCounts.ActualActualAfb.YearFraction(start, start));
    }
}
