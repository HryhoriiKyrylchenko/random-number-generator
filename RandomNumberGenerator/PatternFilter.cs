namespace NumberGenerator;

/// <summary>One common pattern that can be excluded from a draw.</summary>
/// <param name="Description">Shown on the filter screen.</param>
/// <param name="OnByDefault">Whether the rule is on when the app starts.</param>
/// <param name="Matches">
/// Takes unique positive numbers in ascending order and says if they have the pattern.
/// </param>
internal sealed record PatternRule(
    string Description,
    bool OnByDefault,
    Func<int[], bool> Matches);

/// <summary>
/// Detects number patterns that many lottery players pick.
/// Excluding them does not improve the odds of winning; it only makes
/// sharing a prize less likely.
/// </summary>
internal static class PatternFilter
{
    /// <summary>The smallest set the rules are meant for.</summary>
    public const int MinSetSize = 5;

    /// <summary>The largest number <see cref="LowNumbers"/> counts as low.</summary>
    public const int LastDayOfMonth = 31;

    private const int MaxRunLength = 3;
    private const int MaxFromSameTen = 3;
    private const int MaxWithSameLastDigit = 3;
    private const int MinCommonDivisor = 3;

    public static PatternRule LongRun { get; } = new(
        $"{MaxRunLength + 1} or more numbers in a row",
        OnByDefault: true,
        HasLongRun);

    public static PatternRule EqualSteps { get; } = new(
        "Equal steps between all numbers",
        OnByDefault: true,
        HasEqualSteps);

    public static PatternRule SameParity { get; } = new(
        "All odd or all even",
        OnByDefault: true,
        IsAllOddOrAllEven);

    public static PatternRule SameTen { get; } = new(
        $"{MaxFromSameTen + 1} or more from the same ten",
        OnByDefault: true,
        numbers => LargestGroup(numbers, number => (number - 1) / 10) > MaxFromSameTen);

    public static PatternRule SameLastDigit { get; } = new(
        $"{MaxWithSameLastDigit + 1} or more with the same last digit",
        OnByDefault: true,
        numbers => LargestGroup(numbers, number => number % 10) > MaxWithSameLastDigit);

    public static PatternRule CommonDivisor { get; } = new(
        $"All multiples of the same number, {MinCommonDivisor} or higher",
        OnByDefault: true,
        numbers => numbers.Aggregate(GreatestCommonDivisor) >= MinCommonDivisor);

    public static PatternRule LowNumbers { get; } = new(
        $"All numbers {LastDayOfMonth} or lower",
        OnByDefault: false,
        numbers => numbers[^1] <= LastDayOfMonth);

    // Screen order. Must stay below the rules it lists.
    public static IReadOnlyList<PatternRule> All { get; } =
    [
        LongRun,
        EqualSteps,
        SameParity,
        SameTen,
        SameLastDigit,
        CommonDivisor,
        LowNumbers
    ];

    // Must stay below All.
    public static IReadOnlyList<PatternRule> Defaults { get; } =
        [.. All.Where(rule => rule.OnByDefault)];

    /// <param name="numbers">
    /// Unique positive numbers in ascending order. Meant for sets of five or
    /// more: any two numbers count as equal steps, so redrawing a pair until
    /// it passes would never end.
    /// </param>
    /// <param name="rules">The rules to apply; with none, nothing is a pattern.</param>
    public static bool HasCommonPattern(int[] numbers, IReadOnlyCollection<PatternRule> rules) =>
        rules.Any(rule => rule.Matches(numbers));

    private static bool HasLongRun(int[] numbers)
    {
        var runLength = 1;

        for (var i = 1; i < numbers.Length; i++)
        {
            runLength = numbers[i] == numbers[i - 1] + 1 ? runLength + 1 : 1;

            if (runLength > MaxRunLength)
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasEqualSteps(int[] numbers)
    {
        var step = numbers[1] - numbers[0];

        for (var i = 2; i < numbers.Length; i++)
        {
            if (numbers[i] - numbers[i - 1] != step)
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsAllOddOrAllEven(int[] numbers) =>
        numbers.All(int.IsOddInteger) || numbers.All(int.IsEvenInteger);

    private static int LargestGroup(int[] numbers, Func<int, int> groupOf) =>
        numbers.CountBy(groupOf).Max(group => group.Value);

    private static int GreatestCommonDivisor(int a, int b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }

        return a;
    }
}
