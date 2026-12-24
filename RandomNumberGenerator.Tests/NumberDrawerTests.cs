namespace NumberGenerator.Tests;

// The generator cannot be seeded, so these tests check rules that hold for every draw.
// Where a test also relies on chance, its comment gives the odds of a false failure.
public class NumberDrawerTests
{
    // Missing one of three values in 200 draws: 3 * (2/3)^200, below 1e-34 per case.
    [Theory]
    [InlineData(1, 3)]
    [InlineData(int.MaxValue - 2, int.MaxValue)] // Used to crash.
    [InlineData(int.MinValue, int.MinValue + 2)]
    public void GenerateInclusive_SmallRange_ReturnsEveryValueAndNothingElse(int minimum, int maximum)
    {
        var drawn = Enumerable.Range(0, 200)
            .Select(_ => NumberDrawer.GenerateInclusive(minimum, maximum))
            .ToHashSet();

        Assert.Equal([minimum, minimum + 1, maximum], drawn.Order());
    }

    [Theory]
    [InlineData(1, int.MaxValue)]
    [InlineData(int.MinValue + 1, int.MaxValue)]
    public void GenerateInclusive_LargeRangeEndingAtIntMaxValue_StaysInRange(int minimum, int maximum)
    {
        for (var i = 0; i < 200; i++)
        {
            Assert.InRange(NumberDrawer.GenerateInclusive(minimum, maximum), minimum, maximum);
        }
    }

    // All 200 draws having the same sign: 2 * (1/2)^200, below 1e-59.
    [Fact]
    public void GenerateInclusive_FullIntRange_ReturnsBothSigns()
    {
        var drawn = Enumerable.Range(0, 200)
            .Select(_ => NumberDrawer.GenerateInclusive(int.MinValue, int.MaxValue))
            .ToArray();

        Assert.Contains(drawn, number => number < 0);
        Assert.Contains(drawn, number => number >= 0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public void GenerateInclusive_MinimumEqualsMaximum_ReturnsThatValue(int value) =>
        Assert.Equal(value, NumberDrawer.GenerateInclusive(value, value));

    // Many draws, so that a missing sort or repeated numbers cannot slip through.
    [Theory]
    [InlineData(5, 1, 50)]
    [InlineData(2, 1, 12)]
    [InlineData(6, 1, 49)]
    public void DrawUnique_GamePool_ReturnsSortedUniqueNumbersInRange(int count, int minimum, int maximum)
    {
        for (var i = 0; i < 1_000; i++)
        {
            var numbers = NumberDrawer.DrawUnique(count, minimum, maximum);

            AssertValidSet(numbers, count, minimum, maximum);
        }
    }

    [Fact]
    public void DrawUnique_CountEqualsRangeSize_ReturnsEveryNumber()
    {
        var numbers = NumberDrawer.DrawUnique(12, 1, 12);

        Assert.Equal(Enumerable.Range(1, 12), numbers);
    }

    // An unfiltered draw often has a common pattern, so 10,000 draws expose a missing filter.
    // Each number is in well over 1% of valid sets, so the odds of one never being drawn
    // are below 50 * 0.99^10000, about 1e-42.
    [Theory]
    [InlineData(5, 1, 50)]
    [InlineData(6, 1, 49)]
    public void DrawFiltered_GamePool_ReturnsValidSetsWithoutCommonPatterns(int count, int minimum, int maximum)
    {
        var drawn = new HashSet<int>();

        for (var i = 0; i < 10_000; i++)
        {
            var numbers = NumberDrawer.DrawFiltered(count, minimum, maximum);

            AssertValidSet(numbers, count, minimum, maximum);
            Assert.False(
                PatternFilter.HasCommonPattern(numbers),
                $"Common pattern: {string.Join(", ", numbers)}");

            drawn.UnionWith(numbers);
        }

        Assert.Equal(Enumerable.Range(minimum, maximum - minimum + 1), drawn.Order());
    }

    // Every filtered set is checked, so a missing filter cannot slip through:
    // over 10% of EuroJackpot and Lotto draws have a common pattern.
    [Theory]
    [InlineData("EuroJackpot")]
    [InlineData("Lotto")]
    public void DrawDistinctSets_RealGame_ReturnsRequestedNumberOfValidDistinctSets(string name)
    {
        var game = name == "Lotto" ? LotteryGame.Lotto : LotteryGame.EuroJackpot;

        for (var i = 0; i < 10; i++)
        {
            var sets = NumberDrawer.DrawDistinctSets(game, LotteryGame.MaxSets);

            Assert.Equal(LotteryGame.MaxSets, sets.Count);
            Assert.All(sets, set => AssertValidGameSet(game, set));
            AssertDistinct(sets);
        }
    }

    [Fact]
    public void DrawDistinctSets_OneSet_ReturnsOneSet() =>
        Assert.Single(NumberDrawer.DrawDistinctSets(LotteryGame.Lotto, 1));

    // All 6 sets exist only once, so repeats must be redrawn. Without that, one
    // request has no repeat with odds 6!/6^6 (under 2%), and 20 in a row never.
    [Fact]
    public void DrawDistinctSets_EveryCombinationOfOnePool_ReturnsEachOnce()
    {
        var game = TinyGame(new NumberPool("Numbers", 2, 1, 4, ExcludePatterns: false));

        for (var i = 0; i < 20; i++)
        {
            var sets = NumberDrawer.DrawDistinctSets(game, 6);

            Assert.Equal(6, sets.Count);
            Assert.All(sets, set => AssertValidGameSet(game, set));
            AssertDistinct(sets);
        }
    }

    // 2 first numbers times 3 second numbers: sets may share the numbers of one pool.
    [Fact]
    public void DrawDistinctSets_SeveralPools_TreatsAllPoolsTogetherAsOneSet()
    {
        var game = TinyGame(
            new NumberPool("First", 1, 1, 2, ExcludePatterns: false),
            new NumberPool("Second", 1, 1, 3, ExcludePatterns: false));

        var sets = NumberDrawer.DrawDistinctSets(game, 6);

        Assert.Equal(6, sets.Count);
        Assert.All(sets, set => AssertValidGameSet(game, set));
        AssertDistinct(sets);
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(7)] // Only 6 sets exist.
    public void DrawDistinctSets_InvalidCount_Throws(int count)
    {
        var game = TinyGame(new NumberPool("Numbers", 2, 1, 4, ExcludePatterns: false));

        Assert.Throws<ArgumentOutOfRangeException>(
            nameof(count),
            () => NumberDrawer.DrawDistinctSets(game, count));
    }

    private static LotteryGame TinyGame(params NumberPool[] pools) =>
        new("Test", "Test", "Test", pools);

    private static void AssertValidGameSet(LotteryGame game, int[][] set)
    {
        Assert.Equal(game.Pools.Count, set.Length);

        foreach (var (pool, numbers) in game.Pools.Zip(set))
        {
            AssertValidSet(numbers, pool.Count, pool.Minimum, pool.Maximum);
            Assert.False(
                pool.ExcludePatterns && PatternFilter.HasCommonPattern(numbers),
                $"Common pattern: {string.Join(", ", numbers)}");
        }
    }

    private static void AssertDistinct(IReadOnlyList<int[][]> sets) =>
        Assert.Distinct(
            sets.Select(set => string.Join(';', set.Select(numbers => string.Join(',', numbers)))));

    private static void AssertValidSet(int[] numbers, int count, int minimum, int maximum)
    {
        Assert.Equal(count, numbers.Length);
        Assert.Equal(numbers.Distinct().Order(), numbers);
        Assert.All(numbers, number => Assert.InRange(number, minimum, maximum));
    }

    // Without the check these calls would never return.
    [Theory]
    [InlineData(13, 1, 12)]
    [InlineData(2, int.MaxValue, int.MaxValue)]
    public void DrawUnique_CountLargerThanRange_Throws(int count, int minimum, int maximum) =>
        Assert.Throws<ArgumentOutOfRangeException>(
            nameof(count),
            () => NumberDrawer.DrawUnique(count, minimum, maximum));

    // Four numbers are fewer than the filter is meant for. With a maximum
    // of 31 every set matches a pattern, so the call would never return.
    [Theory]
    [InlineData(4, 50, "count")]
    [InlineData(5, 31, "maximum")]
    public void DrawFiltered_UnsuitablePool_Throws(int count, int maximum, string parameter) =>
        Assert.Throws<ArgumentOutOfRangeException>(
            parameter,
            () => NumberDrawer.DrawFiltered(count, 1, maximum));
}
