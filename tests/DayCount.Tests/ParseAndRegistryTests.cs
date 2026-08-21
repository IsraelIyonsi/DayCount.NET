using DayCount;

namespace DayCount.Tests;

public class ParseAndRegistryTests
{
    [Theory]
    [InlineData("ACT/360")]
    [InlineData("act/360")]
    [InlineData("  ACT / 360 ")]
    [InlineData("Actual/360")]
    [InlineData("A/360")]
    public void Parse_resolves_name_and_aliases_case_and_space_insensitively(string input)
    {
        Assert.Same(DayCounts.Actual360, DayCounts.Parse(input));
    }

    [Theory]
    [InlineData("30E/360 ISDA", "30E/360 ISDA")]
    [InlineData("German", "30E/360 ISDA")]
    [InlineData("Eurobond", "30E/360")]
    [InlineData("Bond Basis", "30/360")]
    [InlineData("ISMA", "ACT/ACT ICMA")]
    [InlineData("AFB", "ACT/ACT AFB")]
    [InlineData("Actual/Actual AFB", "ACT/ACT AFB")]
    public void Parse_resolves_specific_aliases(string input, string expectedName)
    {
        Assert.Equal(expectedName, DayCounts.Parse(input).Name);
    }

    [Fact]
    public void TryParse_returns_false_for_unknown()
    {
        Assert.False(DayCounts.TryParse("not-a-convention", out var convention));
        Assert.Null(convention);
    }

    [Fact]
    public void TryParse_returns_false_for_null_or_blank()
    {
        Assert.False(DayCounts.TryParse(null, out var fromNull));
        Assert.Null(fromNull);
        Assert.False(DayCounts.TryParse("   ", out var fromBlank));
        Assert.Null(fromBlank);
    }

    [Theory]
    [InlineData("30U/360")]
    [InlineData("360/360")]
    [InlineData("30/360 SIA")]
    [InlineData("30/360 US EOM")]
    public void The_sia_february_variant_aliases_resolve_to_the_sia_convention(string alias)
    {
        // 30U/360 and 360/360 imply the SIA February end-of-month rule; they must resolve to the
        // distinct SIA convention, NOT to plain Bond Basis.
        Assert.Same(DayCounts.Thirty360Sia, DayCounts.Parse(alias));
        Assert.NotSame(DayCounts.Thirty360, DayCounts.Parse(alias));
    }

    [Fact]
    public void Parse_throws_for_unknown()
    {
        Assert.Throws<ArgumentException>(() => DayCounts.Parse("nope"));
    }

    [Fact]
    public void All_contains_every_convention_with_unique_names()
    {
        Assert.Equal(11, DayCounts.All.Count);
        var names = DayCounts.All.Select(c => c.Name).ToList();
        Assert.Equal(names.Count, names.Distinct().Count());
    }

    [Fact]
    public void Every_convention_round_trips_through_its_own_name()
    {
        foreach (var convention in DayCounts.All)
        {
            Assert.Same(convention, DayCounts.Parse(convention.Name));
        }
    }
}
