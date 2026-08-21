using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>
/// Actual/365 No-Leap (NL/365). Actual days excluding every 29 February in the period,
/// over a fixed 365 denominator.
/// </summary>
public sealed class Actual365NoLeap : DayCountConventionBase
{
    /// <inheritdoc/>
    public override string Name => "NL/365";

    /// <inheritdoc/>
    protected override int DayCountOrdered(DateOnly start, DateOnly end) =>
        DateMath.ActualDays(start, end) - DateMath.LeapDaysAfter(start, end);

    /// <inheritdoc/>
    protected override decimal YearFractionOrdered(DateOnly start, DateOnly end, CouponPeriod? period) =>
        (decimal)DayCountOrdered(start, end) / Constants.DaysInStandardYear;
}
