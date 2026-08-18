using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>
/// 30/360 Bond Basis (the ISDA 2006 4.16(f) convention, matching the published example table).
/// D1 = 30 if D1 is 31; then D2 = 30 if D2 is 31 and D1 is 30. No February end-of-month rule
/// (that is the SIA/30U variant, deferred).
/// </summary>
public sealed class Thirty360 : Thirty360ConventionBase
{
    public override string Name => "30/360";

    protected override (int D1, int D2) Adjust(DateOnly start, DateOnly end)
    {
        var d1 = start.Day;
        var d2 = end.Day;

        if (d1 == Constants.Day31)
        {
            d1 = Constants.LastDayOf30360Month;
        }

        if (d2 == Constants.Day31 && d1 == Constants.LastDayOf30360Month)
        {
            d2 = Constants.LastDayOf30360Month;
        }

        return (d1, d2);
    }
}
