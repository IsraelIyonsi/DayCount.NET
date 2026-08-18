using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>
/// Shared core for the 30/360 family. Each variant supplies only its day-of-month adjustment;
/// the day-count formula and year fraction are common.
/// Days = 360 * (Y2 - Y1) + 30 * (M2 - M1) + (D2adj - D1adj), year fraction = Days / 360.
/// </summary>
public abstract class Thirty360ConventionBase : DayCountConventionBase
{
    protected override int DayCountOrdered(DateOnly start, DateOnly end)
    {
        var (d1, d2) = Adjust(start, end);
        return (Constants.Days360Year * (end.Year - start.Year))
             + (Constants.Days360Month * (end.Month - start.Month))
             + (d2 - d1);
    }

    protected override decimal YearFractionOrdered(DateOnly start, DateOnly end, CouponPeriod? period) =>
        (decimal)DayCountOrdered(start, end) / Constants.Days360Year;

    /// <summary>Returns the adjusted days of month for start (D1) and end (D2).</summary>
    protected abstract (int D1, int D2) Adjust(DateOnly start, DateOnly end);
}
