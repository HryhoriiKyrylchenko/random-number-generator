using System.Numerics;
using System.Security.Cryptography;

namespace NumberGenerator;

static class NumberDrawer
{
    public static int GenerateInclusive(int minimum, int maximum)
    {
        if (maximum < int.MaxValue)
        {
            return RandomNumberGenerator.GetInt32(minimum, maximum + 1);
        }

        // GetInt32 excludes its upper bound, so maximum + 1 would overflow here.
        // Shift the range down by one instead, unless it covers every int.
        return minimum > int.MinValue
            ? RandomNumberGenerator.GetInt32(minimum - 1, maximum) + 1
            : BitConverter.ToInt32(RandomNumberGenerator.GetBytes(sizeof(int)));
    }

    // Returns distinct sets, each holding one sorted array per pool of the game.
    // A repeated set is redrawn as a whole, so no combination is favoured.
    public static IReadOnlyList<int[][]> DrawDistinctSets(LotteryGame game, int count)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(count, LotteryGame.MinSets);

        // Asking for more sets than exist would never end. The filter is not
        // counted here, which only matters for pools far smaller than real games.
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            (BigInteger)count,
            CountCombinations(game),
            nameof(count));

        var drawn = new HashSet<string>();
        var sets = new List<int[][]>(count);

        while (sets.Count < count)
        {
            var set = DrawSet(game);

            if (drawn.Add(SetKey(set)))
            {
                sets.Add(set);
            }
        }

        return sets;
    }

    private static int[][] DrawSet(LotteryGame game) =>
        game.Pools.Select(DrawPool).ToArray();

    private static int[] DrawPool(NumberPool pool) =>
        pool.ExcludePatterns
            ? DrawFiltered(pool.Count, pool.Minimum, pool.Maximum)
            : DrawUnique(pool.Count, pool.Minimum, pool.Maximum);

    // For example "3,12,25;2,11". The pools are sorted, so equal sets give equal keys.
    private static string SetKey(int[][] set) =>
        string.Join(';', set.Select(numbers => string.Join(',', numbers)));

    // How many different sets the game's pools allow, before filtering.
    private static BigInteger CountCombinations(LotteryGame game) =>
        game.Pools.Aggregate(
            BigInteger.One,
            (total, pool) => total * CountCombinations(pool));

    // "Size choose count". It is 0 when the pool asks for more numbers than it has.
    private static BigInteger CountCombinations(NumberPool pool)
    {
        var size = (long)pool.Maximum - pool.Minimum + 1;
        var combinations = BigInteger.One;

        for (var i = 1; i <= pool.Count; i++)
        {
            combinations = combinations * (size - pool.Count + i) / i;
        }

        return combinations;
    }

    // Redraws the whole set until it has no common pattern, so every
    // remaining combination stays equally likely. Returns sorted numbers.
    public static int[] DrawFiltered(
        int count,
        int minimum,
        int maximum)
    {
        // Catches the obvious pools for which the loop below might never end.
        // Unusual ones, such as 5 of 41-50, are not detected.
        ArgumentOutOfRangeException.ThrowIfLessThan(
            count,
            PatternFilter.MinSetSize);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
            maximum,
            PatternFilter.LastDayOfMonth);

        int[] numbers;

        do
        {
            numbers = DrawUnique(count, minimum, maximum);
        }
        while (PatternFilter.HasCommonPattern(numbers));

        return numbers;
    }

    // Returns sorted numbers.
    public static int[] DrawUnique(
        int count,
        int minimum,
        int maximum)
    {
        // long, because the size of the full int range does not fit in an int.
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            count,
            (long)maximum - minimum + 1);

        var numbers = new HashSet<int>();

        while (numbers.Count < count)
        {
            var randomNumber = GenerateInclusive(minimum, maximum);

            numbers.Add(randomNumber);
        }

        return numbers.Order().ToArray();
    }
}
