using System.Diagnostics.CodeAnalysis;
using DayCount.Conventions;

namespace DayCount;

/// <summary>
/// The built-in day-count conventions as singletons, plus name and alias lookup.
/// </summary>
public static class DayCounts
{
    public static readonly IDayCountConvention Actual360 = new Actual360();
    public static readonly IDayCountConvention Actual365Fixed = new Actual365Fixed();
    public static readonly IDayCountConvention ActualActualIsda = new ActualActualIsda();
    public static readonly IDayCountConvention ActualActualIcma = new ActualActualIcma();
    public static readonly IDayCountConvention Actual365NoLeap = new Actual365NoLeap();
    public static readonly IDayCountConvention Thirty360 = new Thirty360();
    public static readonly IDayCountConvention ThirtyE360 = new ThirtyE360();
    public static readonly IDayCountConvention ThirtyE360Isda = new ThirtyE360Isda();
    public static readonly IDayCountConvention OneOne = new OneOne();

    private static readonly IReadOnlyList<IDayCountConvention> AllConventions = new[]
    {
        Actual360,
        Actual365Fixed,
        ActualActualIsda,
        ActualActualIcma,
        Actual365NoLeap,
        Thirty360,
        ThirtyE360,
        ThirtyE360Isda,
        OneOne,
    };

    private static readonly IReadOnlyDictionary<string, IDayCountConvention> ByAlias = BuildAliasMap();

    /// <summary>All built-in conventions, for enumeration or differential testing.</summary>
    public static IReadOnlyList<IDayCountConvention> All => AllConventions;

    /// <summary>Resolves a convention by canonical name or common alias (case-insensitive).</summary>
    /// <exception cref="ArgumentException">The name matches no known convention.</exception>
    public static IDayCountConvention Parse(string nameOrAlias)
    {
        if (TryParse(nameOrAlias, out var convention))
        {
            return convention;
        }

        throw new ArgumentException($"Unknown day-count convention: '{nameOrAlias}'.", nameof(nameOrAlias));
    }

    /// <summary>Attempts to resolve a convention by canonical name or common alias (case-insensitive).</summary>
    public static bool TryParse(string? nameOrAlias, [NotNullWhen(true)] out IDayCountConvention? convention)
    {
        if (!string.IsNullOrWhiteSpace(nameOrAlias)
            && ByAlias.TryGetValue(Normalize(nameOrAlias), out var match))
        {
            convention = match;
            return true;
        }

        convention = null;
        return false;
    }

    private static IReadOnlyDictionary<string, IDayCountConvention> BuildAliasMap()
    {
        var map = new Dictionary<string, IDayCountConvention>(StringComparer.Ordinal);

        // Dedupe a convention's own keys (its canonical name is repeated in the alias list for
        // readability), but map.Add still throws if two DIFFERENT conventions claim the same key,
        // so a future cross-convention collision fails fast in tests.
        void Add(IDayCountConvention convention, params string[] aliases)
        {
            foreach (var key in aliases.Prepend(convention.Name).Select(Normalize).Distinct(StringComparer.Ordinal))
            {
                map.Add(key, convention);
            }
        }

        Add(Actual360, "ACT/360", "Actual/360", "A/360", "French");
        Add(Actual365Fixed, "ACT/365F", "ACT/365 Fixed", "Actual/365 Fixed", "A/365F", "English");
        Add(ActualActualIsda, "ACT/ACT ISDA", "Actual/Actual ISDA", "ACT/ACT", "ActActISDA", "Historical");
        Add(ActualActualIcma, "ACT/ACT ICMA", "Actual/Actual ICMA", "ACT/ACT ISMA", "ISMA", "Bond");
        Add(Actual365NoLeap, "NL/365", "ACT/365 No Leap", "Actual/365 No Leap", "NL365");
        // Note: 30U/360 and 360/360 (the SIA February end-of-month variant) are deliberately
        // NOT aliased here, because this class implements ISDA 4.16(f) without that rule.
        Add(Thirty360, "30/360", "30/360 Bond Basis", "Bond Basis");
        Add(ThirtyE360, "30E/360", "Eurobond Basis", "Eurobond");
        Add(ThirtyE360Isda, "30E/360 ISDA", "German", "30/360 German");
        Add(OneOne, "1/1");

        return map;
    }

    private const int StackallocCharLimit = 256;

    private static string Normalize(string value)
    {
        // Cap the stack path so a large caller-supplied string cannot overflow the thread stack.
        Span<char> buffer = value.Length <= StackallocCharLimit
            ? stackalloc char[StackallocCharLimit]
            : new char[value.Length];
        var length = 0;
        foreach (var c in value)
        {
            if (!char.IsWhiteSpace(c))
            {
                buffer[length++] = char.ToUpperInvariant(c);
            }
        }

        return new string(buffer[..length]);
    }
}
