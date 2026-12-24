using System.Globalization;

namespace NumberGenerator;

internal static class ConsoleApp
{
    private const string SingleNumberOption = "1";

    // Run fills this with the default rules; changes are kept until it returns.
    private static readonly HashSet<PatternRule> ActiveRules = [];

    private enum ScreenResult
    {
        Completed,
        Cancelled,
        ExitRequested
    }

    public static void Run()
    {
        ActiveRules.Clear();
        ActiveRules.UnionWith(PatternFilter.Defaults);

        ScreenResult result;

        do
        {
            result = ShowMenu();

            if (result == ScreenResult.Completed)
            {
                result = WaitForNextAction();
            }
        }
        while (result != ScreenResult.ExitRequested);

        Console.WriteLine("Application closed.");
    }

    private static ScreenResult ShowMenu()
    {
        ClearScreen();
        DisplayMenu();

        var selection = ConsoleInput.ReadInput();

        if (ConsoleInput.IsExit(selection))
        {
            return ScreenResult.ExitRequested;
        }

        return ConsoleInput.IsCancel(selection)
            ? ScreenResult.Cancelled
            : RunOption(selection);
    }

    private static ScreenResult RunOption(string selection)
    {
        if (selection == SingleNumberOption)
        {
            return GenerateSingleNumber();
        }

        if (FindGame(selection) is { } game)
        {
            return GenerateGameSets(game);
        }

        if (selection == FilterOption())
        {
            return ShowFilterScreen();
        }

        ConsoleInput.DisplayError(
            $"Invalid option. Please select {DescribeOptions()}.");

        return ScreenResult.Completed;
    }

    // Stays on the screen until the user goes back or exits. An invalid choice
    // does not redraw it, so that the error stays visible.
    private static ScreenResult ShowFilterScreen()
    {
        DisplayFilterScreen();

        while (true)
        {
            var input = ConsoleInput.ReadInput();

            if (ConsoleInput.IsExit(input))
            {
                return ScreenResult.ExitRequested;
            }

            if (input.Length == 0 || ConsoleInput.IsCancel(input))
            {
                return ScreenResult.Cancelled;
            }

            if (ApplyFilterChoice(input))
            {
                DisplayFilterScreen();
            }
            else
            {
                ConsoleInput.DisplayError(
                    $"Invalid option. Please enter a number from {FilterChoice(0)} " +
                    $"to {TurnAllOffChoice()}, or press Enter to return to the menu.");
                Console.WriteLine();
                Console.Write("Select an option: ");
            }
        }
    }

    private static void DisplayFilterScreen()
    {
        ClearScreen();
        Console.WriteLine("=== Pattern filter ===");
        Console.WriteLine();

        for (var index = 0; index < PatternFilter.All.Count; index++)
        {
            var rule = PatternFilter.All[index];
            var marker = ActiveRules.Contains(rule) ? "[on] " : "[off]";

            Console.WriteLine($"{FilterChoice(index)}. {marker} {rule.Description}");
        }

        Console.WriteLine($"{TurnAllOnChoice()}. Turn all rules on");
        Console.WriteLine($"{TurnAllOffChoice()}. Turn all rules off");
        Console.WriteLine();
        Console.WriteLine("Type a number to apply it.");
        Console.WriteLine("Press Enter or type 'cancel' to return to the menu.");
        Console.WriteLine("Type 'exit' to close the application.");
        Console.WriteLine();
        Console.Write("Select an option: ");
    }

    // Returns false when the input is not one of the listed numbers.
    private static bool ApplyFilterChoice(string input)
    {
        if (input == TurnAllOnChoice())
        {
            ActiveRules.UnionWith(PatternFilter.All);
            return true;
        }

        if (input == TurnAllOffChoice())
        {
            ActiveRules.Clear();
            return true;
        }

        for (var index = 0; index < PatternFilter.All.Count; index++)
        {
            if (input == FilterChoice(index))
            {
                ToggleRule(PatternFilter.All[index]);
                return true;
            }
        }

        return false;
    }

    private static void ToggleRule(PatternRule rule)
    {
        if (!ActiveRules.Remove(rule))
        {
            ActiveRules.Add(rule);
        }
    }

    // The rules are numbered from 1, followed by the two actions for all of them.
    private static string FilterChoice(int index) =>
        (index + 1).ToString(CultureInfo.InvariantCulture);

    private static string TurnAllOnChoice() => FilterChoice(PatternFilter.All.Count);

    private static string TurnAllOffChoice() => FilterChoice(PatternFilter.All.Count + 1);

    // Console.Clear throws when output goes to a file or pipe.
    private static void ClearScreen()
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("=================================");
        Console.WriteLine("       RANDOM NUMBER GENERATOR   ");
        Console.WriteLine("=================================");
        Console.WriteLine();
        Console.WriteLine($"{SingleNumberOption}. Generate one random number");

        for (var index = 0; index < LotteryGame.All.Count; index++)
        {
            Console.WriteLine(
                $"{GameOption(index)}. {LotteryGame.All[index].MenuLabel}");
        }

        Console.WriteLine(
            $"{FilterOption()}. Pattern filter ({DescribeRuleCount()} on)");

        Console.WriteLine();
        Console.WriteLine("Type 'cancel' to return to the menu.");
        Console.WriteLine("Type 'exit' to close the application.");
        Console.WriteLine();
        Console.Write("Select an option: ");
    }

    // Games are listed after the single number option, so they start at 2.
    private static string GameOption(int index) =>
        (index + 2).ToString(CultureInfo.InvariantCulture);

    // The filter screen is listed after the last game.
    private static string FilterOption() => GameOption(LotteryGame.All.Count);

    // For example "6 of 7 rules".
    private static string DescribeRuleCount() =>
        $"{ActiveRules.Count} of {PatternFilter.All.Count} rules";

    // Names the filtered pools only when the game also has unfiltered ones.
    private static string DescribeFilter(LotteryGame game)
    {
        if (ActiveRules.Count == 0)
        {
            return "Pattern filter: off, all combinations are possible.";
        }

        var filtered = game.Pools
            .Where(pool => pool.ExcludePatterns)
            .Select(pool => pool.Label)
            .ToArray();
        var scope = filtered.Length == game.Pools.Count
            ? ""
            : $" ({string.Join(", ", filtered)} only)";

        return $"Pattern filter: {DescribeRuleCount()} on{scope}.";
    }

    private static LotteryGame? FindGame(string selection)
    {
        for (var index = 0; index < LotteryGame.All.Count; index++)
        {
            if (selection == GameOption(index))
            {
                return LotteryGame.All[index];
            }
        }

        return null;
    }

    // For example "1, 2, 3 or 4".
    private static string DescribeOptions()
    {
        var gameOptions = Enumerable
            .Range(0, LotteryGame.All.Count)
            .Select(GameOption);

        string[] leading = [SingleNumberOption, .. gameOptions];

        return $"{string.Join(", ", leading)} or {FilterOption()}";
    }

    private static ScreenResult GenerateSingleNumber()
    {
        ClearScreen();
        Console.WriteLine("=== Generate One Random Number ===");
        Console.WriteLine();

        var minimumResult = ConsoleInput.ReadInteger("Enter minimum value:");

        if (minimumResult.IsCancelled)
        {
            return ScreenResult.Cancelled;
        }

        if (minimumResult.IsExitRequested)
        {
            return ScreenResult.ExitRequested;
        }

        var maximumResult = ConsoleInput.ReadInteger("Enter maximum value:");

        if (maximumResult.IsCancelled)
        {
            return ScreenResult.Cancelled;
        }

        if (maximumResult.IsExitRequested)
        {
            return ScreenResult.ExitRequested;
        }

        var minimum = minimumResult.Value;
        var maximum = maximumResult.Value;

        if (minimum >= maximum)
        {
            ConsoleInput.DisplayError(
                "Minimum value must be less than maximum value.");
            return ScreenResult.Completed;
        }

        var randomNumber = NumberDrawer.GenerateInclusive(minimum, maximum);

        Console.WriteLine();
        Console.WriteLine($"Generated number: {randomNumber}");

        return ScreenResult.Completed;
    }

    private static ScreenResult GenerateGameSets(LotteryGame game)
    {
        ClearScreen();
        Console.WriteLine($"=== {game.Title} ===");
        Console.WriteLine(DescribeFilter(game));
        Console.WriteLine();

        var countResult = ConsoleInput.ReadIntegerInRange(
            $"How many sets? ({LotteryGame.MinSets}-{LotteryGame.MaxSets}, " +
            $"Enter for {LotteryGame.MinSets})",
            LotteryGame.MinSets,
            LotteryGame.MaxSets,
            defaultValue: LotteryGame.MinSets);

        if (countResult.IsCancelled)
        {
            return ScreenResult.Cancelled;
        }

        if (countResult.IsExitRequested)
        {
            return ScreenResult.ExitRequested;
        }

        var sets = NumberDrawer.DrawDistinctSets(
            game,
            countResult.Value,
            ActiveRules);

        if (sets.Count == 1)
        {
            DisplaySet(game, sets[0]);
        }
        else
        {
            DisplaySetList(game, sets);
        }

        return ScreenResult.Completed;
    }

    private static void DisplaySet(LotteryGame game, int[][] set)
    {
        for (var index = 0; index < game.Pools.Count; index++)
        {
            Console.WriteLine();
            Console.WriteLine($"{DescribePool(game.Pools[index])}:");
            Console.WriteLine(string.Join("  ", set[index]));
        }
    }

    // One numbered line per set, with the pools named once above the list.
    private static void DisplaySetList(LotteryGame game, IReadOnlyList<int[][]> sets)
    {
        const string PoolSeparator = "  |  ";

        var positionWidth = sets.Count.ToString(CultureInfo.InvariantCulture).Length;

        Console.WriteLine();
        Console.WriteLine(
            $"{string.Join(PoolSeparator, game.Pools.Select(DescribePool))}:");

        for (var index = 0; index < sets.Count; index++)
        {
            var position = (index + 1)
                .ToString(CultureInfo.InvariantCulture)
                .PadLeft(positionWidth);
            var pools = sets[index].Select(FormatAligned);

            Console.WriteLine($"{position}.  {string.Join(PoolSeparator, pools)}");
        }
    }

    // For example "Euro numbers (1-12)".
    private static string DescribePool(NumberPool pool) =>
        $"{pool.Label} ({pool.Minimum}-{pool.Maximum})";

    // Pads to two characters, so the numbers line up between lines.
    private static string FormatAligned(int[] numbers) =>
        string.Join("  ", numbers.Select(number => $"{number,2}"));

    private static ScreenResult WaitForNextAction()
    {
        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the menu.");

        return ConsoleInput.IsExit(ConsoleInput.ReadInput())
            ? ScreenResult.ExitRequested
            : ScreenResult.Completed;
    }
}
