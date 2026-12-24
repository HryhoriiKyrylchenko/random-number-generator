# Random Number Generator

A .NET console app that generates random numbers and lottery picks.

| Option | What it generates |
|---|---|
| 1 | One random whole number in a range you choose, both ends included |
| 2 | EuroJackpot: 5 main numbers from 1–50 and 2 Euro numbers from 1–12 |
| 3 | Lotto (Poland): 6 numbers from 1–49 |

## Run it

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```
dotnet run --project RandomNumberGenerator
```

Choose an option from the menu. At the menu or a number prompt, type `cancel` to return to the menu. Type `exit` at any prompt to close the app.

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

The tests check each pattern rule and count the accepted combinations across every possible Lotto and EuroJackpot main-number draw.
