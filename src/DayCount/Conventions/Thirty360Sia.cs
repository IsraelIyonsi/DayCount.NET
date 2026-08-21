using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>
/// 30U/360 (30/360 US "SIA", also written 360/360). The 30/360 Bond Basis rules plus the SIA
/// February end-of-month adjustment, which is applied first:
/// <list type="bullet">
/// <item>if the start date is the last day of February and the end date is also the last day of
/// February, set D2 = 30;</item>
/// <item>if the start date is the last day of February, set D1 = 30.</item>
/// </list>
/// The normal 30/360 US rules (D1 = 30 if 31; then D2 = 30 if 31 and D1 is 30) follow. This is the
/// variant deliberately excluded from <see cref="Thirty360"/> (Bond Basis); on February end-of-month
/// leap cases the two disagree, for example 29 Feb 2008 to 28 Feb 2009 is 360 here versus 359 under
/// Bond Basis.
/// </summary>
public sealed class Thirty360Sia : Thirty360ConventionBase
{
    /// <inheritdoc/>
    public override string Name => "30U/360";

    /// <inheritdoc/>
    protected override (int D1, int D2) Adjust(DateOnly start, DateOnly end)
    {
        var d1 = start.Day;
        var d2 = end.Day;

        if (DateMath.IsLastDayOfFebruary(start))
        {
            if (DateMath.IsLastDayOfFebruary(end))
            {
                d2 = Constants.LastDayOf30360Month;
            }

            d1 = Constants.LastDayOf30360Month;
        }

        return ApplyBondBasis(d1, d2);
    }
}
