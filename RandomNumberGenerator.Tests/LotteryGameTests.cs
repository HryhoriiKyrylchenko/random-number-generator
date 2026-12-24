namespace NumberGenerator.Tests;

public class LotteryGameTests
{
    [Fact]
    public void All_Games_AreEuroJackpotThenLotto() =>
        Assert.Equal([LotteryGame.EuroJackpot, LotteryGame.Lotto], LotteryGame.All);

    [Fact]
    public void EuroJackpot_Pools_AreFiveOfFiftyFilteredAndTwoOfTwelveUnfiltered() =>
        Assert.Equal(
            [(5, 1, 50, true), (2, 1, 12, false)],
            Rules(LotteryGame.EuroJackpot));

    [Fact]
    public void Lotto_Pools_AreSixOfFortyNineFiltered() =>
        Assert.Equal(
            [(6, 1, 49, true)],
            Rules(LotteryGame.Lotto));

    // With all rules on, NumberDrawer.DrawFiltered rejects any other pool.
    [Fact]
    public void All_FilteredPools_SuitTheFilter() =>
        Assert.All(
            LotteryGame.All.SelectMany(game => game.Pools).Where(pool => pool.ExcludePatterns),
            pool =>
            {
                Assert.True(pool.Count >= PatternFilter.MinSetSize, $"{pool.Label} draws only {pool.Count}.");
                Assert.True(pool.Maximum > PatternFilter.LastDayOfMonth, $"{pool.Label} ends at {pool.Maximum}.");
            });

    private static IEnumerable<(int Count, int Minimum, int Maximum, bool ExcludePatterns)> Rules(
        LotteryGame game) =>
        game.Pools.Select(pool => (pool.Count, pool.Minimum, pool.Maximum, pool.ExcludePatterns));
}
