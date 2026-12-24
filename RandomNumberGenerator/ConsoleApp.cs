using System.Globalization;

namespace NumberGenerator;

static class ConsoleApp
{
    private const string SingleNumberOption = "1";

    private enum ScreenResult
    {
        Completed,
        Cancelled,
        ExitRequested
    }

    public static void Run()
    {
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

        ConsoleInput.DisplayError(
            $"Invalid option. Please select {DescribeOptions()}.");

        return ScreenResult.Completed;
    }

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

        Console.WriteLine();
        Console.WriteLine("Type 'cancel' to return to the menu.");
        Console.WriteLine("Type 'exit' to close the application.");
        Console.WriteLine();
        Console.Write("Select an option: ");
    }

    // Games are listed after the single number option, so they start at 2.
    private static string GameOption(int index) =>
        (index + 2).ToString(CultureInfo.InvariantCulture);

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

    // For example "1, 2 or 3".
    private static string DescribeOptions()
    {
        var gameOptions = Enumerable
            .Range(0, LotteryGame.All.Count)
            .Select(GameOption)
            .ToArray();

        string[] leading = [SingleNumberOption, .. gameOptions[..^1]];

        return $"{string.Join(", ", leading)} or {gameOptions[^1]}";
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
        Console.WriteLine(game.FilterNote);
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

        var sets = NumberDrawer.DrawDistinctSets(game, countResult.Value);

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
