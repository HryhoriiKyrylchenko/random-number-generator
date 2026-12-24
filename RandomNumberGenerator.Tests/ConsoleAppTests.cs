using System.Text.RegularExpressions;

namespace NumberGenerator.Tests;

// Drives the app through the console, as a user does. The console is shared by the whole
// process and xUnit runs classes in parallel, so every test that uses it belongs here.
public partial class ConsoleAppTests
{
    private const string ScreenTitle = "=== Pattern filter ===";
    private const string MenuTitle = "RANDOM NUMBER GENERATOR";
    private const string Closed = "Application closed.";

    // Draw tests request this many lists of MaxSets sets each.
    private const int Lists = 10;

    private static readonly int RuleCount = PatternFilter.All.Count;

    // Menu choices: the single number, then the games, then the filter screen.
    private static readonly string FilterScreen = Text(LotteryGame.All.Count + 2);
    private static readonly string TurnAllOn = Text(RuleCount + 1);
    private static readonly string TurnAllOff = Text(RuleCount + 2);

    public static TheoryData<int> RuleIndexes => new(Enumerable.Range(0, PatternFilter.All.Count));

    [Fact]
    public void Menu_AtStart_ShowsSixOfSevenRulesOn()
    {
        var output = RunApp();

        Assert.Contains("Pattern filter (6 of 7 rules on)", output);
    }

    [Fact]
    public void FilterScreen_AtStart_ListsEveryRuleWithAllButTheLastOn()
    {
        var output = RunApp(FilterScreen);

        string[] markers = ["[on] ", "[on] ", "[on] ", "[on] ", "[on] ", "[on] ", "[off]"];
        var expected = PatternFilter.All.Select(
            (rule, index) => $"{index + 1}. {markers[index]} {rule.Description}");

        Assert.Equal(expected, RuleLine().Matches(output).Select(match => match.Value));
    }

    // The last rule starts off, so it is turned on first and then off.
    [Theory]
    [MemberData(nameof(RuleIndexes))]
    public void FilterScreen_ChooseRuleTwice_FlipsOnlyThatRuleAndBack(int index)
    {
        var choice = Text(index + 1);

        var screens = Screens(RunApp(FilterScreen, choice, choice));

        var flipped = DefaultStates();
        flipped[index] = !flipped[index];
        Assert.Equal([DefaultStates(), flipped, DefaultStates()], screens);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FilterScreen_TurnAllRules_SwitchesEveryRuleAndTheMenuCount(bool on)
    {
        var output = RunApp(FilterScreen, on ? TurnAllOn : TurnAllOff, "");

        Assert.Equal(Enumerable.Repeat(on, RuleCount), Screens(output)[^1]);
        Assert.Contains($"Pattern filter ({(on ? RuleCount : 0)} of {RuleCount} rules on)", output);
    }

    [Theory]
    [InlineData("")]
    [InlineData("cancel")]
    public void FilterScreen_EnterOrCancel_ReturnsStraightToTheMenu(string input)
    {
        var output = RunApp(FilterScreen, input);

        Assert.Equal(2, Count(output, MenuTitle));
        Assert.Equal(1, Count(output, ScreenTitle));
        Assert.DoesNotContain("Error:", output);
        Assert.DoesNotContain("Press Enter to return to the menu.", output);
    }

    // With null the input just ends. With "exit" the line after it must not be read.
    [Theory]
    [InlineData("exit")]
    [InlineData(null)]
    public void FilterScreen_ExitOrClosedInput_ClosesTheApp(string? input)
    {
        var output = input is null ? RunApp(FilterScreen) : RunApp(FilterScreen, input, "");

        Assert.EndsWith($"Select an option: {Closed}\n", output);
        Assert.Equal(1, Count(output, MenuTitle));
    }

    public static TheoryData<string> InvalidChoices => new("0", Text(PatternFilter.All.Count + 3), "abc");

    [Theory]
    [MemberData(nameof(InvalidChoices))]
    public void FilterScreen_InvalidChoice_ShowsErrorWithoutRedrawing(string choice)
    {
        var output = RunApp(FilterScreen, choice);

        Assert.Contains("Error: Invalid option. Please enter a number from 1 to 9", output);
        Assert.Equal(1, Count(output, ScreenTitle));
    }

    [Theory]
    [MemberData(nameof(InvalidChoices))]
    public void FilterScreen_InvalidChoice_ChangesNoRule(string choice)
    {
        var screens = Screens(RunApp(FilterScreen, choice, "", FilterScreen));

        Assert.Equal([DefaultStates(), DefaultStates()], screens);
    }

    [Fact]
    public void FilterScreen_ValidChoiceAfterInvalidOne_IsApplied()
    {
        var screens = Screens(RunApp(FilterScreen, "abc", "1"));

        Assert.Equal(2, screens.Count);
        Assert.False(screens[^1][0]);
    }

    [Fact]
    public void Run_AfterLeavingTheScreenAndDrawing_KeepsTheSwitches()
    {
        var lotto = GameChoice(LotteryGame.Lotto);

        // Turn rule 1 off, leave, draw one set, return to the menu and reopen the screen.
        var output = RunApp(FilterScreen, "1", "", lotto, "", "", FilterScreen);

        Assert.Contains("Pattern filter: 5 of 7 rules on.", output);

        // The screen as opened, after the choice, and reopened.
        var flipped = DefaultStates();
        flipped[0] = false;
        Assert.Equal([DefaultStates(), flipped, flipped], Screens(output));
    }

    // Turning all on adds a rule to the defaults and turning all off removes some.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Run_CalledAgain_StartsWithTheDefaultRules(bool on)
    {
        RunApp(FilterScreen, on ? TurnAllOn : TurnAllOff);

        var screens = Screens(RunApp(FilterScreen));

        Assert.Equal([DefaultStates()], screens);
    }

    [Theory]
    [InlineData("Lotto", "Pattern filter: 6 of 7 rules on.")]
    [InlineData("EuroJackpot", "Pattern filter: 6 of 7 rules on (Main numbers only).")]
    public void GameScreen_DefaultRules_ShowsTheFilterNote(string name, string note)
    {
        var output = RunApp(GameChoice(RealGame(name)));

        Assert.Contains($"\n{note}\n", output);
    }

    [Theory]
    [InlineData("Lotto")]
    [InlineData("EuroJackpot")]
    public void GameScreen_AllRulesOff_SaysTheFilterIsOff(string name)
    {
        var output = RunApp(FilterScreen, TurnAllOff, "", GameChoice(RealGame(name)));

        Assert.Contains("\nPattern filter: off, all combinations are possible.\n", output);
    }

    // Rule 7 is off at start. About 4.5% of Lotto and 7.6% of EuroJackpot sets that pass the
    // default rules are all 31 or lower. If the switch did not reach the drawing, the chance
    // of missing it in 1,000 sets is about 0.955^1000, or 1e-20. With a working switch this
    // test cannot fail.
    [Theory]
    [InlineData("Lotto")]
    [InlineData("EuroJackpot")]
    public void GameScreen_LowNumbersRuleOn_DrawsNoSetWithAnyPattern(string name)
    {
        var lowNumbersChoice = Text(PatternFilter.All.ToList().IndexOf(PatternFilter.LowNumbers) + 1);

        var sets = DrawMainNumbers(RealGame(name), lowNumbersChoice);

        Assert.DoesNotContain(sets, set => PatternFilter.HasCommonPattern(set, PatternFilter.All));
    }

    // The default rules reject over 7% of all sets (154,792 of 2,118,760 for EuroJackpot,
    // 1,121,668 of 13,983,816 for Lotto), so with the rules off, no such set among 1,000
    // has odds below 0.93^1000, about 3e-32.
    [Theory]
    [InlineData("Lotto")]
    [InlineData("EuroJackpot")]
    public void GameScreen_AllRulesOff_DrawsSetsWithPatterns(string name)
    {
        var sets = DrawMainNumbers(RealGame(name), TurnAllOff);

        Assert.Contains(sets, set => PatternFilter.HasCommonPattern(set, PatternFilter.Defaults));
    }

    // Applies one choice on the filter screen, then returns the first pool of every set shown.
    private static List<int[]> DrawMainNumbers(LotteryGame game, string filterChoice)
    {
        string[] request = [GameChoice(game), Text(LotteryGame.MaxSets), ""];

        var output = RunApp(
            [FilterScreen, filterChoice, "", .. Enumerable.Repeat(request, Lists).SelectMany(lines => lines)]);

        var sets = SetLine().Matches(output)
            .Select(match => match.Groups[1].Value
                .Split('|')[0]
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray())
            .ToList();

        Assert.Equal(Lists * LotteryGame.MaxSets, sets.Count);
        Assert.All(sets, set => Assert.Equal(game.Pools[0].Count, set.Length));

        return sets;
    }

    // Types the lines and returns everything the app printed. When they run out, the app exits.
    private static string RunApp(params string[] lines)
    {
        var originalIn = Console.In;
        var originalOut = Console.Out;
        using var input = new StringReader(string.Concat(lines.Select(line => line + "\n")));
        using var output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);
            ConsoleApp.Run();
        }
        finally
        {
            Console.SetIn(originalIn);
            Console.SetOut(originalOut);
        }

        return output.ToString().ReplaceLineEndings("\n");
    }

    // For each time the filter screen was drawn, whether each listed rule was on.
    private static List<bool[]> Screens(string output) =>
        [.. output.Split(ScreenTitle)
            .Skip(1)
            .Select(screen => RuleLine().Matches(screen)
                .Select(match => match.Groups[1].Value == "on")
                .ToArray())];

    private static bool[] DefaultStates() =>
        [.. PatternFilter.All.Select(rule => rule.OnByDefault)];

    private static int Count(string output, string text) => output.Split(text).Length - 1;

    private static string Text(int number) =>
        number.ToString(System.Globalization.CultureInfo.InvariantCulture);

    private static string GameChoice(LotteryGame game) =>
        Text(LotteryGame.All.ToList().IndexOf(game) + 2);

    private static LotteryGame RealGame(string name) =>
        name == "Lotto" ? LotteryGame.Lotto : LotteryGame.EuroJackpot;

    // For example "1. [on]  4 or more numbers in a row".
    [GeneratedRegex(@"^\d+\. \[(on|off)\].*$", RegexOptions.Multiline)]
    private static partial Regex RuleLine();

    // A line of a set list, such as " 12.   3  14  15  27  33  |   2  11".
    [GeneratedRegex(@"^ *\d+\.  ([ \d|]+)$", RegexOptions.Multiline)]
    private static partial Regex SetLine();
}
