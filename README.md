# Random Number Generator

[![Build and test](https://github.com/HryhoriiKyrylchenko/random-number-generator/actions/workflows/ci.yml/badge.svg)](https://github.com/HryhoriiKyrylchenko/random-number-generator/actions/workflows/ci.yml)

A .NET console app that generates random numbers and lottery picks.

| Option | What it does |
|---|---|
| 1 | Generates one random whole number in a range you choose, both ends included |
| 2 | Generates EuroJackpot sets: 5 main numbers from 1–50 and 2 Euro numbers from 1–12 |
| 3 | Generates Lotto (Poland) sets: 6 numbers from 1–49 |
| 4 | Opens the [pattern filter](#excluded-patterns), where you switch its rules on or off |

## Download

Get the `.exe` for 64-bit Windows from the [latest release](https://github.com/HryhoriiKyrylchenko/random-number-generator/releases/latest). You don't need to install .NET. The file isn't digitally signed, so Windows may show a warning before it runs.

## Run it from source

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```
dotnet run --project RandomNumberGenerator
```

Choose an option from the menu. At the menu or a number prompt, type `cancel` to return to the menu. Type `exit` at any prompt to close the app.

For EuroJackpot and Lotto the app then asks how many sets to generate: a whole number from 1 to 100, or just Enter for one. No set appears twice in one list; EuroJackpot sets with the same main numbers but different Euro numbers count as different. Several sets are shown as a numbered list:

```
Main numbers (1-50)  |  Euro numbers (1-12):
1.   4  11  23  38  47  |   2   9
2.   8  19  27  33  50  |   5  11
3.   1  14  22  36  41  |   2   9
```

## Build a standalone .exe

```
dotnet publish RandomNumberGenerator -p:PublishProfile=win-x64
```

This creates `artifacts/win-x64/RandomNumberGenerator.exe`, a single file of about 19 MB. It runs on 64-bit Windows without .NET installed.

## How random are the numbers?

The app uses .NET's `System.Security.Cryptography.RandomNumberGenerator`, which draws from the operating system's cryptographic generator. The numbers can't practically be predicted, and each draw gives every number in the range the same chance. The filter described below then rejects some lottery sets, unless you turn its rules off.

## Excluded patterns

Lotto numbers and the main EuroJackpot numbers are redrawn if they match a rule that is on. The two Euro numbers are never filtered, and no set appears twice in one list.

| Rule | Excludes sets with | At start |
|---|---|---|
| 1 | 4 or more numbers in a row | on |
| 2 | equal steps between all numbers, such as 4 11 18 25 32 39 | on |
| 3 | all numbers odd or all even | on |
| 4 | 4 or more numbers from the same ten (1–10, 11–20 and so on) | on |
| 5 | 4 or more numbers with the same last digit | on |
| 6 | all numbers multiples of the same number, 3 or higher | on |
| 7 | all numbers 31 or lower, as in picks based on dates | off |

With the rules that are on at start, about 8% of Lotto combinations and 7% of EuroJackpot main-number combinations are removed, and the remaining ones stay equally likely. Turning rule 7 on as well raises this to about 12% and 14%. The remaining combinations are still equally likely, but numbers above 31 then come up slightly more often, because rule 7 removes only sets of lower numbers.

To switch rules, choose option 4 in the menu. The filter screen shows each rule as on or off: type a rule's number to switch it, 8 to turn all rules on, or 9 to turn all of them off. Press Enter or type `cancel` to return to the menu. Your choice lasts until you close the app; it isn't saved.

**Filtering does not improve your chance of winning.** Every combination has the same odds. Avoiding popular patterns can only make you less likely to share a prize.

The rules are in [PatternFilter.cs](RandomNumberGenerator/PatternFilter.cs), with their limits as constants at the top.

## Run the tests

```
dotnet test
```

The tests check each pattern rule and count the rejected and accepted combinations across every possible Lotto and EuroJackpot main-number draw. They also cover the random drawing, lists of several sets, the game definitions, the limits on the number of sets, and the pattern filter screen.

## License

[MIT](LICENSE)
