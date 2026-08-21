using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>
/// Actual/Actual ISDA (Historical). Splits the period at each calendar-year boundary and
/// weights each part by the days in its own year (366 in a leap year, else 365). A full
/// calendar year is exactly 1, leap or not.
/// </summary>
public sealed class ActualActualIsda : DayCountConventionBase
{
    /// <inheritdoc/>
    public override string Name => "ACT/ACT ISDA";

    /// <inheritdoc/>
    protected override int DayCountOrdered(DateOnly start, DateOnly end) => DateMath.ActualDays(start, end);

    /// <inheritdoc/>
    protected override decimal YearFractionOrdered(DateOnly start, DateOnly end, CouponPeriod? period)
    {
        if (start.Year == end.Year)
        {
            return (decimal)DateMath.ActualDays(start, end) / DateMath.DaysInYear(start.Year);
        }

        var startYearBoundary = new DateOnly(start.Year + 1, 1, 1);
        var endYearBoundary = new DateOnly(end.Year, 1, 1);

        var fraction = (decimal)DateMath.ActualDays(start, startYearBoundary) / DateMath.DaysInYear(start.Year);
        fraction += end.Year - start.Year - 1;
        fraction += (decimal)DateMath.ActualDays(endYearBoundary, end) / DateMath.DaysInYear(end.Year);
        return fraction;
    }
}
