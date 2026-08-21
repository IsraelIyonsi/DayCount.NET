namespace DayCount.Conventions;

/// <summary>
/// Handles the shared sign and ordering rules so each convention only implements the
/// ordered-date arithmetic (start &lt;= end). Guarantees the symmetry invariant
/// f(a, b) == -f(b, a) and f(a, a) == 0 for every convention.
/// </summary>
public abstract class DayCountConventionBase : IDayCountConvention
{
    /// <inheritdoc/>
    public abstract string Name { get; }

    /// <inheritdoc/>
    public int DayCount(DateOnly start, DateOnly end)
    {
        if (start == end)
        {
            return 0;
        }

        return start < end
            ? DayCountOrdered(start, end)
            : -DayCountOrdered(end, start);
    }

    /// <inheritdoc/>
    public decimal YearFraction(DateOnly start, DateOnly end, CouponPeriod? period = null)
    {
        if (start == end)
        {
            return 0m;
        }

        return start < end
            ? YearFractionOrdered(start, end, period)
            : -YearFractionOrdered(end, start, period);
    }

    /// <summary>Day count for ordered dates where start &lt; end.</summary>
    protected abstract int DayCountOrdered(DateOnly start, DateOnly end);

    /// <summary>Year fraction for ordered dates where start &lt; end.</summary>
    protected abstract decimal YearFractionOrdered(DateOnly start, DateOnly end, CouponPeriod? period);
}
