namespace NumberGenerator.Tests;

public class EuroJackpotExhaustiveTests
{
    // The expected counts come from an independent implementation of the rules.
    [Fact]
    public void Rules_EveryEuroJackpotCombination_RejectAndAcceptExpectedCounts()
    {
        var result = CombinationCounter.Count(count: 5, maximum: 50);

        Assert.Equal(2_118_760, result.Total);
        Assert.Equal([2_116, 288, 106_260, 43_260, 2_260, 5_433, 169_911], result.RejectedByRule);
        Assert.Equal(1_963_968, result.AcceptedByDefaults);
        Assert.Equal(1_815_530, result.AcceptedByAll);
    }
}
