using DayCount;

namespace DayCount.Tests;

/// <summary>
/// Worked-example day counts for 30U/360 (SIA), contrasted against plain 30/360 Bond Basis. The
/// SIA February end-of-month rule is the only difference between the two, so every leap / Feb-EOM
/// row below has a Bond Basis value that deliberately differs, while the non-February rows agree.
/// Columns: Sia = 30U/360 SIA, Bond = 30/360 Bond Basis.
/// </summary>
public class Thirty360SiaVectorTests
{
    public static TheoryData<int, int, int, int, int, int, int, int> Vectors => new()
    {
        // y1, m1, d1, y2, m2, d2, Sia, Bond
        // Both dates last-of-February: SIA forces D1=30 and D2=30.
        { 2008, 2, 29, 2009, 2, 28, 360, 359 }, // leap start -> non-leap end
        { 2007, 2, 28, 2008, 2, 29, 360, 361 }, // non-leap start -> leap end
        { 2009, 2, 28, 2010, 2, 28, 360, 360 }, // both non-leap: SIA and Bond both 360
        // Start only is last-of-February: SIA forces D1=30, end untouched.
        { 2008, 2, 29, 2008, 6, 30, 120, 121 },
        // End only is last-of-February (start is not): SIA rule does NOT trigger, so it equals Bond.
        { 2007, 1, 31, 2007, 2, 28, 28, 28 },
        // No February involved at all: SIA is identical to Bond Basis.
        { 2007, 1, 15, 2007, 1, 30, 15, 15 },
        { 2007, 3, 31, 2007, 4, 30, 30, 30 },
    };

    [Theory]
    [MemberData(nameof(Vectors))]
    public void Sia_daycounts_match_the_rule_and_differ_from_bond_basis_on_february(
        int y1, int m1, int d1, int y2, int m2, int d2, int sia, int bond)
    {
        var start = new DateOnly(y1, m1, d1);
        var end = new DateOnly(y2, m2, d2);

        Assert.Equal(sia, DayCounts.Thirty360Sia.DayCount(start, end));
        Assert.Equal(bond, DayCounts.Thirty360.DayCount(start, end));
    }

    [Theory]
    [MemberData(nameof(Vectors))]
    public void Sia_year_fraction_is_daycount_over_360(
        int y1, int m1, int d1, int y2, int m2, int d2, int sia, int bond)
    {
        _ = bond;
        var start = new DateOnly(y1, m1, d1);
        var end = new DateOnly(y2, m2, d2);

        Assert.Equal(sia / 360m, DayCounts.Thirty360Sia.YearFraction(start, end));
    }
}
