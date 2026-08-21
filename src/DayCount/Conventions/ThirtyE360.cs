using DayCount.Internal;

namespace DayCount.Conventions;

/// <summary>
/// 30E/360 (Eurobond Basis). D1 = 30 if D1 is 31; D2 = 30 if D2 is 31 (unconditional).
/// This unconditional D2 rule is the only difference from 30/360 Bond Basis.
/// </summary>
public sealed class ThirtyE360 : Thirty360ConventionBase
{
    /// <inheritdoc/>
    public override string Name => "30E/360";

    /// <inheritdoc/>
    protected override (int D1, int D2) Adjust(DateOnly start, DateOnly end)
    {
        var d1 = start.Day == Constants.Day31 ? Constants.LastDayOf30360Month : start.Day;
        var d2 = end.Day == Constants.Day31 ? Constants.LastDayOf30360Month : end.Day;
        return (d1, d2);
    }
}
