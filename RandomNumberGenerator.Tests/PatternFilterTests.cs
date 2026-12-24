namespace NumberGenerator.Tests;

// A rejected set breaks only the rule under test.
// Six numbers are Lotto (1-49) sets, five numbers are EuroJackpot (1-50) sets.
public class PatternFilterTests
{
    // The runs cross a ten boundary, so the same-ten rule does not also match.
    [Theory]
    [InlineData(new[] { 9, 10, 11, 12, 25, 40 })]
    [InlineData(new[] { 3, 14, 39, 40, 41, 42 })]
    [InlineData(new[] { 19, 20, 21, 22, 40 })]
    public void HasCommonPattern_FourConsecutiveNumbers_ReturnsTrue(int[] numbers) =>
        AssertRejectedOnlyBy(PatternFilter.LongRun, numbers);

    [Theory]
    [InlineData(new[] { 9, 10, 11, 25, 40, 44 })]
    [InlineData(new[] { 3, 14, 25, 39, 40, 41 })]
    [InlineData(new[] { 19, 20, 21, 40, 45 })]
    [InlineData(new[] { 9, 10, 11, 39, 40, 41 })] // Two separate runs of three do not add up.
    public void HasCommonPattern_ThreeConsecutiveNumbers_ReturnsFalse(int[] numbers) =>
        AssertAccepted(numbers);

    // The step must be odd: an even step makes all numbers odd or all even.
    [Theory]
    [InlineData(new[] { 1, 10, 19, 28, 37, 46 })]
    [InlineData(new[] { 2, 13, 24, 35, 46 })]
    public void HasCommonPattern_EqualStepsBetweenAllNumbers_ReturnsTrue(int[] numbers) =>
        AssertRejectedOnlyBy(PatternFilter.EqualSteps, numbers);

    [Theory]
    [InlineData(new[] { 1, 10, 19, 28, 37, 47 })]
    [InlineData(new[] { 2, 10, 19, 28, 37, 46 })]
    [InlineData(new[] { 1, 10, 20, 29, 38, 47 })] // Only the second step differs.
    [InlineData(new[] { 2, 13, 25, 36, 47 })]
    [InlineData(new[] { 2, 13, 24, 35, 47 })]
    public void HasCommonPattern_OneStepDiffers_ReturnsFalse(int[] numbers) =>
        AssertAccepted(numbers);

    [Theory]
    [InlineData(new[] { 3, 9, 17, 25, 33, 47 })]
    [InlineData(new[] { 3, 9, 17, 33, 47 })]
    public void HasCommonPattern_AllOdd_ReturnsTrue(int[] numbers) =>
        AssertRejectedOnlyBy(PatternFilter.SameParity, numbers);

    [Theory]
    [InlineData(new[] { 2, 8, 16, 24, 38, 46 })]
    [InlineData(new[] { 2, 8, 16, 38, 46 })]
    public void HasCommonPattern_AllEven_ReturnsTrue(int[] numbers) =>
        AssertRejectedOnlyBy(PatternFilter.SameParity, numbers);

    [Theory]
    [InlineData(new[] { 3, 9, 17, 25, 34, 47 })]
    [InlineData(new[] { 2, 8, 16, 25, 38, 46 })]
    [InlineData(new[] { 3, 9, 17, 34, 47 })]
    [InlineData(new[] { 2, 8, 17, 38, 46 })]
    public void HasCommonPattern_OneNumberOfOtherParity_ReturnsFalse(int[] numbers) =>
        AssertAccepted(numbers);

    [Theory]
    [InlineData(new[] { 2, 5, 7, 10, 35, 42 })] // 10 belongs to 1-10.
    [InlineData(new[] { 11, 13, 16, 20, 35, 42 })] // 20 belongs to 11-20.
    [InlineData(new[] { 3, 18, 41, 43, 46, 49 })]
    [InlineData(new[] { 11, 13, 14, 18, 42 })]
    public void HasCommonPattern_FourFromSameTen_ReturnsTrue(int[] numbers) =>
        AssertRejectedOnlyBy(PatternFilter.SameTen, numbers);

    [Theory]
    [InlineData(new[] { 5, 7, 10, 11, 35, 42 })] // 11 is outside 1-10.
    [InlineData(new[] { 10, 11, 13, 16, 35, 42 })] // 10 is outside 11-20.
    [InlineData(new[] { 3, 18, 40, 41, 43, 46 })] // 40 is outside 41-50.
    [InlineData(new[] { 11, 13, 14, 35, 42 })]
    public void HasCommonPattern_ThreeFromSameTen_ReturnsFalse(int[] numbers) =>
        AssertAccepted(numbers);

    [Theory]
    [InlineData(new[] { 3, 13, 23, 34, 43, 48 })]
    [InlineData(new[] { 3, 13, 23, 34, 43 })]
    public void HasCommonPattern_FourWithSameLastDigit_ReturnsTrue(int[] numbers) =>
        AssertRejectedOnlyBy(PatternFilter.SameLastDigit, numbers);

    [Theory]
    [InlineData(new[] { 3, 13, 23, 34, 40, 48 })]
    [InlineData(new[] { 3, 13, 23, 34, 48 })]
    public void HasCommonPattern_ThreeWithSameLastDigit_ReturnsFalse(int[] numbers) =>
        AssertAccepted(numbers);

    [Theory]
    [InlineData(new[] { 3, 12, 21, 27, 36, 48 })]
    [InlineData(new[] { 3, 12, 21, 36, 48 })]
    [InlineData(new[] { 7, 14, 28, 35, 42, 49 })]
    [InlineData(new[] { 7, 14, 28, 35, 49 })]
    public void HasCommonPattern_AllMultiplesOfThreeOrMore_ReturnsTrue(int[] numbers) =>
        AssertRejectedOnlyBy(PatternFilter.CommonDivisor, numbers);

    // A common divisor of exactly 2 cannot be tested apart from the all-even rule.
    [Theory]
    [InlineData(new[] { 3, 12, 21, 27, 36, 47 })]
    [InlineData(new[] { 3, 12, 21, 36, 47 })]
    [InlineData(new[] { 7, 14, 28, 35, 42, 48 })]
    public void HasCommonPattern_OneNumberNotAMultiple_ReturnsFalse(int[] numbers) =>
        AssertAccepted(numbers);

    [Theory]
    [InlineData(new[] { 2, 9, 14, 17, 23, 31 })]
    [InlineData(new[] { 2, 9, 14, 23, 31 })]
    public void HasCommonPattern_LargestNumberIs31_ReturnsTrueOnlyWithThatRule(int[] numbers) =>
        AssertRejectedOnlyBy(PatternFilter.LowNumbers, numbers);

    [Theory]
    [InlineData(new[] { 2, 9, 14, 17, 23, 32 })]
    [InlineData(new[] { 2, 9, 14, 23, 32 })]
    public void HasCommonPattern_LargestNumberIs32_ReturnsFalse(int[] numbers) =>
        Assert.False(PatternFilter.HasCommonPattern(numbers, PatternFilter.All));

    [Fact]
    public void HasCommonPattern_NoRules_ReturnsFalse() =>
        Assert.False(PatternFilter.HasCommonPattern([1, 2, 3, 4, 5], []));

    [Fact]
    public void All_Rules_AreInScreenOrder() =>
        Assert.Equal(
            [
                PatternFilter.LongRun,
                PatternFilter.EqualSteps,
                PatternFilter.SameParity,
                PatternFilter.SameTen,
                PatternFilter.SameLastDigit,
                PatternFilter.CommonDivisor,
                PatternFilter.LowNumbers
            ],
            PatternFilter.All);

    [Fact]
    public void Defaults_Rules_AreAllButLowNumbers() =>
        Assert.Equal(
            PatternFilter.All.Where(rule => rule != PatternFilter.LowNumbers),
            PatternFilter.Defaults);

    // Rejected by the rule alone, and accepted when every other rule is on.
    private static void AssertRejectedOnlyBy(PatternRule rule, int[] numbers)
    {
        Assert.True(PatternFilter.HasCommonPattern(numbers, [rule]));
        Assert.False(
            PatternFilter.HasCommonPattern(
                numbers,
                [.. PatternFilter.All.Where(other => other != rule)]));
    }

    private static void AssertAccepted(int[] numbers) =>
        Assert.False(PatternFilter.HasCommonPattern(numbers, PatternFilter.Defaults));
}
