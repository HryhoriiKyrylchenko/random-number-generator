namespace NumberGenerator.Tests;

public class ConsoleInputTests
{
    [Theory]
    [InlineData("", 7)] // Enter gives the default.
    [InlineData("1", 1)]
    [InlineData("100", 100)]
    [InlineData("0", null)]
    [InlineData("101", null)]
    [InlineData("-5", null)]
    [InlineData("2.5", null)]
    [InlineData("abc", null)]
    [InlineData("99999999999", null)]
    public void ParseInRange_OneToHundred_ReturnsNumberOrNull(string input, int? expected) =>
        Assert.Equal(expected, ConsoleInput.ParseInRange(input, 1, 100, defaultValue: 7));
}
