namespace DayCount;

/// <summary>
/// A day-count convention: the numerator day count and the year fraction between two dates.
/// Reversed dates (end before start) return negative results; equal dates return zero.
/// </summary>
public interface IDayCountConvention
{
    /// <summary>Canonical name, for example "ACT/360".</summary>
    string Name { get; }

    /// <summary>The convention's signed day count between <paramref name="start"/> and <paramref name="end"/>.</summary>
    int DayCount(DateOnly start, DateOnly end);

    /// <summary>
    /// The year fraction between <paramref name="start"/> and <paramref name="end"/>.
    /// For schedule-dependent conventions (Actual/Actual ICMA) supply the enclosing
    /// <paramref name="period"/>; other conventions ignore it.
    /// </summary>
    decimal YearFraction(DateOnly start, DateOnly end, CouponPeriod? period = null);
}
