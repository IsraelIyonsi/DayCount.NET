using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>
/// Actual/Actual ICMA (ISMA, "Bond"). Year fraction = actual days in the accrual range over
/// (frequency * actual days in the enclosing coupon period). A regular full period is 1 / frequency.
/// This convention requires the enclosing <see cref="CouponPeriod"/>.
/// </summary>
public sealed class ActualActualIcma : DayCountConventionBase
{
    /// <inheritdoc/>
    public override string Name => "ACT/ACT ICMA";

    /// <inheritdoc/>
    protected override int DayCountOrdered(DateOnly start, DateOnly end) => DateMath.ActualDays(start, end);

    /// <inheritdoc/>
    protected override decimal YearFractionOrdered(DateOnly start, DateOnly end, CouponPeriod? period)
    {
        if (period is null)
        {
            throw new ArgumentException("Actual/Actual ICMA requires a CouponPeriod.", nameof(period));
        }

        var coupon = period.Value;
        var periodDays = DateMath.ActualDays(coupon.PeriodStart, coupon.PeriodEnd);
        if (periodDays <= 0)
        {
            throw new ArgumentException("CouponPeriod.PeriodEnd must be after CouponPeriod.PeriodStart.", nameof(period));
        }

        if (coupon.Frequency <= 0)
        {
            throw new ArgumentException("CouponPeriod.Frequency must be a positive number of coupons per year.", nameof(period));
        }

        return (decimal)DateMath.ActualDays(start, end) / (coupon.Frequency * (decimal)periodDays);
    }
}
