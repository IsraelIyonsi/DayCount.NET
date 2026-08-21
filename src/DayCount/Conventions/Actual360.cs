using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>Actual/360 ("money market"). Year fraction = actual days / 360.</summary>
public sealed class Actual360 : DayCountConventionBase
{
    /// <inheritdoc/>
    public override string Name => "ACT/360";

    /// <inheritdoc/>
    protected override int DayCountOrdered(DateOnly start, DateOnly end) => DateMath.ActualDays(start, end);

    /// <inheritdoc/>
    protected override decimal YearFractionOrdered(DateOnly start, DateOnly end, CouponPeriod? period) =>
        (decimal)DateMath.ActualDays(start, end) / Constants.Days360Year;
}
