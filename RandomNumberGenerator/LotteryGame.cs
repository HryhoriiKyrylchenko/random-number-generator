namespace NumberGenerator;

/// <summary>A set of unique numbers drawn from one range.</summary>
/// <param name="ExcludePatterns">
/// Only for pools of five or more numbers with a maximum above 31, see
/// <see cref="PatternFilter.HasCommonPattern"/>.
/// </param>
sealed record NumberPool(
    string Label,
    int Count,
    int Minimum,
    int Maximum,
    bool ExcludePatterns);

sealed record LotteryGame(
    string MenuLabel,
    string Title,
    string FilterNote,
    IReadOnlyList<NumberPool> Pools)
{
    /// <summary>Fewest sets one request can draw; also the default.</summary>
    public const int MinSets = 1;

    /// <summary>Most sets the app offers to draw at once.</summary>
    public const int MaxSets = 100;

    public static LotteryGame EuroJackpot { get; } = new(
        "Generate EuroJackpot numbers (5+2)",
        "EuroJackpot (5+2)",
        "Common patterns are excluded from the main numbers.",
        [
            new("Main numbers", 5, 1, 50, ExcludePatterns: true),
            new("Euro numbers", 2, 1, 12, ExcludePatterns: false)
        ]);

    public static LotteryGame Lotto { get; } = new(
        "Generate Lotto numbers (Polish, 6 of 49)",
        "Lotto (6 of 49)",
        "Common patterns are excluded.",
        [
            new("Numbers", 6, 1, 49, ExcludePatterns: true)
        ]);

    // Menu order. Must stay below the games it lists.
    public static IReadOnlyList<LotteryGame> All { get; } = [EuroJackpot, Lotto];
}
