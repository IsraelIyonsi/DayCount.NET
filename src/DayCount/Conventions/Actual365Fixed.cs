using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>Actual/365 Fixed ("English"). Year fraction = actual days / 365.</summary>
public sealed class Actual365Fixed : DayCountConventionBase
{
    /// <inheritdoc/>
    public override string Name => "ACT/365F";

    /// <inheritdoc/>
    protected override int DayCountOrdered(DateOnly start, DateOnly end) => DateMath.ActualDays(start, end);

    /// <inheritdoc/>
    protected override decimal YearFractionOrdered(DateOnly start, DateOnly end, CouponPeriod? period) =>
        (decimal)DateMath.ActualDays(start, end) / Constants.DaysInStandardYear;
}
