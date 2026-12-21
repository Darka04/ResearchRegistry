using ResearchRegistry.Api.Services;

namespace ResearchRegistry.Tests;

public class HIndexCalculatorTests
{
    [Theory]
    [InlineData(new int[] { }, 0)]
    [InlineData(new[] { 0, 0, 0 }, 0)]
    [InlineData(new[] { 10 }, 1)]
    [InlineData(new[] { 3, 0, 6, 1, 5 }, 3)]
    [InlineData(new[] { 10, 8, 5, 4, 3 }, 4)]
    [InlineData(new[] { 1, 1, 1, 1 }, 1)]
    [InlineData(new[] { 5, 5, 5, 5, 5 }, 5)]
    public void Calculate_ReturnsExpectedHIndex(int[] counts, int expected)
    {
        Assert.Equal(expected, HIndexCalculator.Calculate(counts));
    }
}
