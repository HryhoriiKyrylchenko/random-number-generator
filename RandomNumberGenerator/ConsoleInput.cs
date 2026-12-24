namespace NumberGenerator;

internal static class ConsoleInput
{
    private const string ExitCommand = "exit";
    private const string CancelCommand = "cancel";

    // A closed input stream (null) counts as an exit request.
    public static string ReadInput()
    {
        return Console.ReadLine()?.Trim() ?? ExitCommand;
    }

    public static IntegerInputResult ReadInteger(string prompt) =>
        PromptForInteger(
            prompt,
            input => int.TryParse(input, out var value) ? value : null,
            "Invalid input. Please enter a valid integer, " +
            "or type 'cancel' or 'exit'.");

    // Accepts a whole number from minimum to maximum; Enter gives the default.
    public static IntegerInputResult ReadIntegerInRange(
        string prompt,
        int minimum,
        int maximum,
        int defaultValue) =>
        PromptForInteger(
            prompt,
            input => ParseInRange(input, minimum, maximum, defaultValue),
            $"Invalid input. Please enter a whole number from {minimum} " +
            $"to {maximum}, or type 'cancel' or 'exit'.");

    // Repeats the prompt until parse returns a value or a command is typed.
    private static IntegerInputResult PromptForInteger(
        string prompt,
        Func<string, int?> parse,
        string errorMessage)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            Console.Write("Input: ");

            var input = ReadInput();

            if (IsExit(input))
            {
                return IntegerInputResult.Exit();
            }

            if (IsCancel(input))
            {
                return IntegerInputResult.Cancel();
            }

            if (parse(input) is { } value)
            {
                return IntegerInputResult.Success(value);
            }

            DisplayError(errorMessage);

            Console.WriteLine();
        }
    }

    // Returns null for invalid input.
    public static int? ParseInRange(
        string input,
        int minimum,
        int maximum,
        int defaultValue)
    {
        if (input.Length == 0)
        {
            return defaultValue;
        }

        return int.TryParse(input, out var value) && value >= minimum && value <= maximum
            ? value
            : null;
    }

    public static bool IsExit(string input) => IsCommand(input, ExitCommand);

    public static bool IsCancel(string input) => IsCommand(input, CancelCommand);

    public static void DisplayError(string message)
    {
        Console.WriteLine();
        Console.WriteLine($"Error: {message}");
    }

    private static bool IsCommand(string input, string command)
    {
        return string.Equals(
            input,
            command,
            StringComparison.OrdinalIgnoreCase);
    }
}
