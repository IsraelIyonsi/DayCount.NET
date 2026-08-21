using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>
/// 30E/360 ISDA ("German"). D1 = 30 if D1 is the last day of its month (including 28/29 Feb);
/// D2 = 30 if D2 is the last day of its month.
/// <para>
/// v1 limitation: the ISDA maturity-date exception (a termination date falling on the last day of
/// February keeps D2 unadjusted) is not modelled, since the accrual API carries no maturity flag.
/// This matches the common non-terminal accrual case.
/// </para>
/// </summary>
public sealed class ThirtyE360Isda : Thirty360ConventionBase
{
    /// <inheritdoc/>
    public override string Name => "30E/360 ISDA";

    /// <inheritdoc/>
    protected override (int D1, int D2) Adjust(DateOnly start, DateOnly end)
    {
        var d1 = DateMath.IsLastDayOfMonth(start) ? Constants.LastDayOf30360Month : start.Day;
        var d2 = DateMath.IsLastDayOfMonth(end) ? Constants.LastDayOf30360Month : end.Day;
        return (d1, d2);
    }
}
