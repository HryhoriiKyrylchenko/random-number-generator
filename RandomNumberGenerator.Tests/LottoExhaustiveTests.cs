namespace NumberGenerator.Tests;

public class LottoExhaustiveTests
{
    // The expected counts come from an independent implementation of the rules.
    [Fact]
    public void Rules_EveryLottoCombination_RejectAndAcceptExpectedCounts()
    {
        var result = CombinationCounter.Count(count: 6, maximum: 49);

        Assert.Equal(13_983_816, result.Total);
        Assert.Equal([43_560, 216, 311_696, 765_996, 43_956, 9_023, 736_281], result.RejectedByRule);
        Assert.Equal(12_862_148, result.AcceptedByDefaults);
        Assert.Equal(12_288_080, result.AcceptedByAll);
    }
}
