# Random Number Generator

[![Build and test](https://github.com/HryhoriiKyrylchenko/random-number-generator/actions/workflows/ci.yml/badge.svg)](https://github.com/HryhoriiKyrylchenko/random-number-generator/actions/workflows/ci.yml)

A .NET console app that generates random numbers and lottery picks.

| Option | What it generates |
|---|---|
| 1 | One random whole number in a range you choose, both ends included |
| 2 | EuroJackpot: 5 main numbers from 1–50 and 2 Euro numbers from 1–12 |
| 3 | Lotto (Poland): 6 numbers from 1–49 |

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

The app uses .NET's `System.Security.Cryptography.RandomNumberGenerator`, which draws from the operating system's cryptographic generator. The numbers can't practically be predicted, and each draw gives every number in the range the same chance. The filter described below then rejects some lottery sets.

## Excluded patterns

Lotto numbers and the main EuroJackpot numbers are redrawn if they match a common pattern:

- 4 or more numbers in a row
- equal steps between all numbers, such as 4 11 18 25 32 39
- all odd or all even
- 4 or more from the same ten (1–10, 11–20 and so on)
- 4 or more with the same last digit
- all multiples of the same number, 3 or higher
- all 31 or lower, as in picks based on dates

This removes about 12% of Lotto combinations and 14% of EuroJackpot main-number combinations. The remaining combinations stay equally likely, but numbers above 31 come up slightly more often, because the last rule removes only sets of lower numbers.

**Filtering does not improve your chance of winning.** Every combination has the same odds. Avoiding popular patterns can only make you less likely to share a prize.

The rules are in [PatternFilter.cs](RandomNumberGenerator/PatternFilter.cs), with their limits as constants at the top.

## Run the tests

```
dotnet test
```

The tests check each pattern rule and count the accepted combinations across every possible Lotto and EuroJackpot main-number draw. They also cover the random drawing, lists of several sets, the game definitions and the limits on the number of sets.

## License

[MIT](LICENSE)
