using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>
/// 1/1. Every distinct pair of dates counts as a single unit period (year fraction 1).
/// DayCount still reports the actual signed days.
/// </summary>
public sealed class OneOne : DayCountConventionBase
{
    /// <inheritdoc/>
    public override string Name => "1/1";

    /// <inheritdoc/>
    protected override int DayCountOrdered(DateOnly start, DateOnly end) => DateMath.ActualDays(start, end);

    /// <inheritdoc/>
    protected override decimal YearFractionOrdered(DateOnly start, DateOnly end, CouponPeriod? period) => 1m;
}
