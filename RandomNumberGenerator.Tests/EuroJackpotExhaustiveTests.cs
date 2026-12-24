namespace NumberGenerator.Tests;

public class EuroJackpotExhaustiveTests
{
    // The expected counts come from an independent implementation of the rules.
    [Fact]
    public void HasCommonPattern_EveryEuroJackpotCombination_AcceptsExpectedCount()
    {
        var result = CombinationCounter.Count(count: 5, maximum: 50);

        Assert.Equal((2_118_760, 1_815_530), result);
    }
}
