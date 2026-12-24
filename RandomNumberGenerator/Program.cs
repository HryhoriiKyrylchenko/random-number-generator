using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using NumberGenerator;

const string exitCommand = "exit";
const string cancelCommand = "cancel";

while (true)
{
    ClearScreen();
    DisplayMenu();

    var selection = ReadInput();

    if (IsCommand(selection, exitCommand))
    {
        break;
    }

    if (IsCommand(selection, cancelCommand))
    {
        continue;
    }

    switch (selection)
    {
        case "1":
            if (!GenerateSingleNumber())
            {
                continue;
            }

            break;

        case "2":
            GenerateEuroJackpotNumbers();
            break;

        case "3":
            GenerateLottoNumbers();
            break;

        default:
            DisplayError("Invalid option. Please select 1, 2 or 3.");
            break;
    }

    if (IsCommand(WaitForNextAction(), exitCommand))
    {
        break;
    }
}

CloseApplication();

[DoesNotReturn]
static void CloseApplication()
{
    Console.WriteLine("Application closed.");
    Environment.Exit(0);
}

// Console.Clear throws when output goes to a file or pipe.
static void ClearScreen()
{
    if (!Console.IsOutputRedirected)
    {
        Console.Clear();
    }
}

static void DisplayMenu()
{
    Console.WriteLine("=================================");
    Console.WriteLine("       RANDOM NUMBER GENERATOR   ");
    Console.WriteLine("=================================");
    Console.WriteLine();
    Console.WriteLine("1. Generate one random number");
    Console.WriteLine("2. Generate EuroJackpot numbers (5+2)");
    Console.WriteLine("3. Generate Lotto numbers (Polish, 6 of 49)");
    Console.WriteLine();
    Console.WriteLine("Type 'cancel' to return to the menu.");
    Console.WriteLine("Type 'exit' to close the application.");
    Console.WriteLine();
    Console.Write("Select an option: ");
}

// Returns false when the user cancels, to go straight back to the menu.
static bool GenerateSingleNumber()
{
    ClearScreen();
    Console.WriteLine("=== Generate One Random Number ===");
    Console.WriteLine();

    var minimumResult = ReadInteger("Enter minimum value:");

    if (minimumResult.IsCancelled)
    {
        return false;
    }

    if (minimumResult.IsExitRequested)
    {
        CloseApplication();
    }

    var maximumResult = ReadInteger("Enter maximum value:");

    if (maximumResult.IsCancelled)
    {
        return false;
    }

    if (maximumResult.IsExitRequested)
    {
        CloseApplication();
    }

    var minimum = minimumResult.Value;
    var maximum = maximumResult.Value;

    if (minimum >= maximum)
    {
        DisplayError("Minimum value must be less than maximum value.");
        return true;
    }

    var randomNumber = GenerateInclusive(minimum, maximum);

    Console.WriteLine();
    Console.WriteLine($"Generated number: {randomNumber}");

    return true;
}

static void GenerateEuroJackpotNumbers()
{
    ClearScreen();
    Console.WriteLine("=== EuroJackpot (5+2) ===");
    Console.WriteLine("Common patterns are excluded from the main numbers.");
    Console.WriteLine();

    const int mainNumbersCount = 5;
    const int mainNumbersMin = 1;
    const int mainNumbersMax = 50;

    const int euroNumbersCount = 2;
    const int euroNumbersMin = 1;
    const int euroNumbersMax = 12;

    var mainNumbers = GenerateFilteredNumbers(
        mainNumbersCount,
        mainNumbersMin,
        mainNumbersMax);

    var euroNumbers = GenerateUniqueNumbers(
        euroNumbersCount,
        euroNumbersMin,
        euroNumbersMax);

    Array.Sort(euroNumbers);

    Console.WriteLine("Main numbers (1-50):");
    Console.WriteLine(string.Join("  ", mainNumbers));

    Console.WriteLine();
    Console.WriteLine("Euro numbers (1-12):");
    Console.WriteLine(string.Join("  ", euroNumbers));
}

static void GenerateLottoNumbers()
{
    ClearScreen();
    Console.WriteLine("=== Lotto (6 of 49) ===");
    Console.WriteLine("Common patterns are excluded.");
    Console.WriteLine();

    const int numbersCount = 6;
    const int numbersMin = 1;
    const int numbersMax = 49;

    var numbers = GenerateFilteredNumbers(
        numbersCount,
        numbersMin,
        numbersMax);

    Console.WriteLine("Numbers (1-49):");
    Console.WriteLine(string.Join("  ", numbers));
}

static int GenerateInclusive(int minimum, int maximum)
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

// Redraws the whole set until it has no common pattern, so every
// remaining combination stays equally likely. Returns sorted numbers.
static int[] GenerateFilteredNumbers(
    int count,
    int minimum,
    int maximum)
{
    int[] numbers;

    do
    {
        numbers = GenerateUniqueNumbers(count, minimum, maximum);
        Array.Sort(numbers);
    }
    while (PatternFilter.HasCommonPattern(numbers));

    return numbers;
}

static int[] GenerateUniqueNumbers(
    int count,
    int minimum,
    int maximum)
{
    var numbers = new HashSet<int>();

    while (numbers.Count < count)
    {
        var randomNumber = GenerateInclusive(minimum, maximum);

        numbers.Add(randomNumber);
    }

    return numbers.ToArray();
}

static IntegerInputResult ReadInteger(string prompt)
{
    while (true)
    {
        Console.WriteLine(prompt);
        Console.Write("Input: ");

        var input = ReadInput();

        if (IsCommand(input, exitCommand))
        {
            return IntegerInputResult.Exit();
        }

        if (IsCommand(input, cancelCommand))
        {
            return IntegerInputResult.Cancel();
        }

        if (int.TryParse(input, out var value))
        {
            return IntegerInputResult.Success(value);
        }

        DisplayError(
            "Invalid input. Please enter a valid integer, " +
            "or type 'cancel' or 'exit'.");

        Console.WriteLine();
    }
}

// A closed input stream (null) counts as an exit request.
static string ReadInput()
{
    return Console.ReadLine()?.Trim() ?? exitCommand;
}

static bool IsCommand(string? input, string command)
{
    return string.Equals(
        input,
        command,
        StringComparison.OrdinalIgnoreCase);
}

static void DisplayError(string message)
{
    Console.WriteLine();
    Console.WriteLine($"Error: {message}");
}

static string WaitForNextAction()
{
    Console.WriteLine();
    Console.WriteLine("Press Enter to return to the menu.");
    return ReadInput();
}
