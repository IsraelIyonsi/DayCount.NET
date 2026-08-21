using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>
/// Actual/Actual AFB (Association Francaise des Banques, "French"). Whole years are counted from the
/// end date backwards: the year count is the largest N for which <c>end.AddYears(-N) &gt;= start</c>.
/// The remaining stub period [start, end.AddYears(-N)] is valued as actual stub days over 366 if that
/// stub contains a 29 February, else 365. The year fraction is the whole-year count plus that stub
/// fraction.
/// <para>
/// Worked derivations (see the vector tests):
/// 2003-11-01 to 2004-05-01 has no whole year (2003-05-01 precedes the start), a 182-day stub, and the
/// stub spans 29 Feb 2004, giving 182/366. 1999-02-01 to 1999-07-01 has no whole year, a 150-day stub,
/// and no 29 Feb, giving 150/365. 2004-02-28 to 2008-02-28 counts four whole years back to a zero-day
/// stub, giving exactly 4.
/// </para>
/// <para>
/// Caveat for reviewers: this implements the plain "count whole years back from the end" rule using
/// calendar year subtraction (which clamps 29 Feb to 28 Feb in a non-leap target year). It does not
/// apply the optional 28-Feb-to-29-Feb re-adjustment that QuantLib's AFB uses; under that variant a
/// span such as 2004-02-28 to 2008-02-28 lands on a one-day leap stub and yields 4 + 1/365 rather than
/// exactly 4.
/// </para>
/// </summary>
public sealed class ActualActualAfb : DayCountConventionBase
{
    /// <inheritdoc/>
    public override string Name => "ACT/ACT AFB";

    /// <inheritdoc/>
    protected override int DayCountOrdered(DateOnly start, DateOnly end) => DateMath.ActualDays(start, end);

    /// <inheritdoc/>
    protected override decimal YearFractionOrdered(DateOnly start, DateOnly end, CouponPeriod? period)
    {
        var wholeYears = 0;
        while (end.AddYears(-(wholeYears + 1)) >= start)
        {
            wholeYears++;
        }

        var stubEnd = end.AddYears(-wholeYears);
        var stubDays = DateMath.ActualDays(start, stubEnd);
        if (stubDays == 0)
        {
            return wholeYears;
        }

        var denominator = DateMath.LeapDaysAfter(start, stubEnd) > 0
            ? Constants.DaysInLeapYear
            : Constants.DaysInStandardYear;

        return wholeYears + ((decimal)stubDays / denominator);
    }
}
