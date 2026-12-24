# Random Number Generator

.NET 11 console app (C#, top-level statements, no runtime NuGet packages). It generates a single random number, EuroJackpot picks (5 of 50 + 2 of 12) and Polish Lotto picks (6 of 49). User-facing description: `README.md`.

## Commands
Run from the repository root:
- Build: `dotnet build RandomNumberGenerator.sln` (keep it at 0 warnings)
- Test: `dotnet test RandomNumberGenerator.sln`
- Run: `dotnet run --project RandomNumberGenerator`
- Check behaviour in the running app: use the `run-app` skill

`global.json` pins the SDK to 11.0.x.

## Layout
- `RandomNumberGenerator/Program.cs`: menu, input handling and number drawing, as static local functions
- `RandomNumberGenerator/PatternFilter.cs`: rules for the excluded patterns, with limits as constants
- `RandomNumberGenerator/IntegerInputResult.cs`: result of a number prompt (value, cancel or exit)
- `RandomNumberGenerator.Tests/`: tests for `PatternFilter` (xUnit v3). Keep the `xunit.v3.mtp-off` package: plain `xunit.v3` makes `dotnet test` fail unless `global.json` opts in to Microsoft.Testing.Platform

## Rules
- **Namespaces:** use `NumberGenerator` (tests: `NumberGenerator.Tests`). A namespace called `RandomNumberGenerator` hides .NET's class of that name and breaks the build. Ignore IDE hints to match the project name.
- **Randomness:** draw only with `System.Security.Cryptography.RandomNumberGenerator`, never `System.Random` or `% n`. For inclusive ranges call `GenerateInclusive`; a plain `maximum + 1` overflows at `int.MaxValue`.
- **Filtering:** redraw the whole set when it matches a pattern. Never swap out single numbers: that makes some combinations more likely than others.
- **Filter scope:** only Lotto and the main EuroJackpot numbers. Never the two Euro numbers: any pair counts as equal steps, so the redraw loop would never end.
- **Changing a filter rule:** update its tests, the expected totals in the exhaustive tests, and the pattern list and percentages in `README.md`. Work out new totals independently of `PatternFilter`; don't copy the number from a failing test.
- **Input:** read through `ReadInput`, which treats closed input as `exit`. Every prompt must accept `exit`; number prompts also accept `cancel`, which goes straight back to the menu.
- **Screen and exit:** use `ClearScreen` (`Console.Clear` throws when output is redirected) and `CloseApplication` (prints the closing message).
- **Wording:** never suggest that filtering improves the odds of winning. It can only make sharing a prize less likely.
