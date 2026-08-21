namespace DayCount.Conventions;

/// <summary>
/// 30/360 Bond Basis (the ISDA 2006 4.16(f) convention, matching the published example table).
/// D1 = 30 if D1 is 31; then D2 = 30 if D2 is 31 and D1 is 30. No February end-of-month rule
/// (that is the 30U/360 SIA variant, see <see cref="Thirty360Sia"/>).
/// </summary>
public sealed class Thirty360 : Thirty360ConventionBase
{
    /// <inheritdoc/>
    public override string Name => "30/360";

    /// <inheritdoc/>
    protected override (int D1, int D2) Adjust(DateOnly start, DateOnly end) =>
        ApplyBondBasis(start.Day, end.Day);
}
