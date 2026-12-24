namespace NumberGenerator;

/// <summary>
/// Detects number patterns that many lottery players pick.
/// Excluding them does not improve the odds of winning; it only makes
/// sharing a prize less likely.
/// </summary>
static class PatternFilter
{
    /// <summary>The smallest set the rules are meant for.</summary>
    public const int MinSetSize = 5;

    /// <summary>Sets with no number above this are always rejected.</summary>
    public const int LastDayOfMonth = 31;

    private const int MaxRunLength = 3;
    private const int MaxFromSameTen = 3;
    private const int MaxWithSameLastDigit = 3;
    private const int MinCommonDivisor = 3;

    /// <param name="numbers">
    /// Unique positive numbers in ascending order. Meant for sets of five or
    /// more: any two numbers count as equal steps, so redrawing a pair until
    /// it passes would never end.
    /// </param>
    public static bool HasCommonPattern(int[] numbers) =>
        HasLongRun(numbers)
        || HasEqualSteps(numbers)
        || IsAllOddOrAllEven(numbers)
        || LargestGroup(numbers, number => (number - 1) / 10) > MaxFromSameTen
        || LargestGroup(numbers, number => number % 10) > MaxWithSameLastDigit
        || numbers.Aggregate(GreatestCommonDivisor) >= MinCommonDivisor
        || numbers[^1] <= LastDayOfMonth;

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
