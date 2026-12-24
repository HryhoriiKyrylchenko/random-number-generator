namespace NumberGenerator.Tests;

public class LottoExhaustiveTests
{
    // The expected counts come from an independent implementation of the rules.
    [Fact]
    public void HasCommonPattern_EveryLottoCombination_AcceptsExpectedCount()
    {
        var result = CombinationCounter.Count(count: 6, maximum: 49);

        Assert.Equal((13_983_816, 12_288_080), result);
    }
}
