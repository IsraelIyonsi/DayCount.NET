namespace DayCount;

/// <summary>
/// The coupon period that encloses the accrual dates, required only by Actual/Actual ICMA.
/// <paramref name="Frequency"/> is the number of coupons per year (1 annual, 2 semi-annual, 4 quarterly, 12 monthly).
/// </summary>
public readonly record struct CouponPeriod(DateOnly PeriodStart, DateOnly PeriodEnd, int Frequency);
