using DayCount;

namespace DayCount.Tests;

/// <summary>
/// Worked-example day counts for the three 30/360 variants. Each row is derived directly from the
/// ISDA 2006 4.16 adjustment rules; the same start/end deliberately produces different day counts
/// across the variants, which is exactly the correctness trap this library removes.
/// Columns: US = 30/360 Bond Basis, E = 30E/360, EIsda = 30E/360 ISDA.
/// </summary>
public class Thirty360VectorTests
{
    public static TheoryData<int, int, int, int, int, int, int, int, int> Vectors => new()
    {
        // y1, m1, d1, y2, m2, d2, US, E, EIsda
        { 2007, 1, 15, 2007, 1, 30, 15, 15, 15 },
        { 2007, 1, 15, 2007, 2, 15, 30, 30, 30 },
        { 2007, 1, 31, 2007, 2, 28, 28, 28, 30 },
        { 2006, 8, 31, 2007, 2, 28, 178, 178, 180 },
        { 2007, 2, 28, 2007, 8, 31, 183, 182, 180 },
        { 2008, 2, 29, 2009, 2, 28, 359, 359, 360 },
        { 2008, 2, 29, 2008, 3, 30, 31, 31, 30 },
        { 2007, 3, 31, 2007, 4, 30, 30, 30, 30 },
        { 2011, 8, 31, 2012, 2, 29, 179, 179, 180 },
    };

    [Theory]
    [MemberData(nameof(Vectors))]
    public void DayCounts_match_isda_rules(
        int y1, int m1, int d1, int y2, int m2, int d2, int us, int e, int eIsda)
    {
        var start = new DateOnly(y1, m1, d1);
        var end = new DateOnly(y2, m2, d2);

        Assert.Equal(us, DayCounts.Thirty360.DayCount(start, end));
        Assert.Equal(e, DayCounts.ThirtyE360.DayCount(start, end));
        Assert.Equal(eIsda, DayCounts.ThirtyE360Isda.DayCount(start, end));
    }

    [Theory]
    [MemberData(nameof(Vectors))]
    public void YearFraction_is_daycount_over_360(
        int y1, int m1, int d1, int y2, int m2, int d2, int us, int e, int eIsda)
    {
        var start = new DateOnly(y1, m1, d1);
        var end = new DateOnly(y2, m2, d2);

        Assert.Equal(us / 360m, DayCounts.Thirty360.YearFraction(start, end));
        Assert.Equal(e / 360m, DayCounts.ThirtyE360.YearFraction(start, end));
        Assert.Equal(eIsda / 360m, DayCounts.ThirtyE360Isda.YearFraction(start, end));
    }
}
