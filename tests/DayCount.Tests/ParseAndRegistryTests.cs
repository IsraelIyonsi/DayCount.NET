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

    [Fact]
    public void The_sia_february_variant_aliases_are_not_registered()
    {
        // 30U/360 and 360/360 imply the SIA February end-of-month rule, which this library
        // does not implement; they must not silently resolve to plain Bond Basis.
        Assert.False(DayCounts.TryParse("30U/360", out _));
        Assert.False(DayCounts.TryParse("360/360", out _));
        Assert.Throws<ArgumentException>(() => DayCounts.Parse("30U/360"));
    }

    [Fact]
    public void Parse_throws_for_unknown()
    {
        Assert.Throws<ArgumentException>(() => DayCounts.Parse("nope"));
    }

    [Fact]
    public void All_contains_every_convention_with_unique_names()
    {
        Assert.Equal(9, DayCounts.All.Count);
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
