# Random Number Generator

.NET 11 console app (C#, top-level statements, no runtime NuGet packages). It generates a single random number, EuroJackpot picks (5 of 50 + 2 of 12) and Polish Lotto picks (6 of 49). User-facing description: `README.md`.

## Commands
Run from the repository root:
- Build: `dotnet build RandomNumberGenerator.sln` (keep it at 0 warnings)
- Test: `dotnet test RandomNumberGenerator.sln`
- Run: `dotnet run --project RandomNumberGenerator`
- Standalone Windows `.exe`: `dotnet publish RandomNumberGenerator -p:PublishProfile=win-x64` (output in `artifacts/win-x64/`, not committed). It is trimmed, so avoid reflection and fix trim warnings
- Check behaviour in the running app: use the `run-app` skill

`global.json` pins the SDK to 11.0.x.

`.github/workflows/ci.yml` checks formatting, builds and tests on Linux and Windows for pushes to `main` and pull requests. Before pushing, run `dotnet format RandomNumberGenerator.sln --verify-no-changes`: the build does not catch every formatting problem.

`.github/workflows/release.yml` publishes a GitHub release with the `.exe` when a tag like `v1.2.3` is pushed. This is public: push a tag only when the user asks for a release. Starting the workflow by hand is a test build that publishes nothing.

## Layout
- `RandomNumberGenerator/Program.cs`: only starts the app
- `RandomNumberGenerator/ConsoleApp.cs`: menu loop, screens including the filter screen, and results
- `RandomNumberGenerator/ConsoleInput.cs`: reading input, the `exit` and `cancel` commands, error messages
- `RandomNumberGenerator/NumberDrawer.cs`: all random drawing, including the filtered redraw
- `RandomNumberGenerator/LotteryGame.cs`: each game's texts and number pools. To add a game, define it here and list it in `All`; the menu builds itself from that list
- `RandomNumberGenerator/PatternFilter.cs`: the rules for the excluded patterns, with limits as constants. To add a rule, define it here and list it in `All`; the filter screen builds itself from that list
- `RandomNumberGenerator/IntegerInputResult.cs`: result of a number prompt (value, cancel or exit)
- `RandomNumberGenerator.Tests/`: tests for `PatternFilter`, `NumberDrawer`, `LotteryGame`, the parsing in `ConsoleInput`, and the filter screen in `ConsoleApp` (xUnit v3). `ConsoleAppTests` runs the whole app with typed input. Keep every test that uses the console in that class: test classes run in parallel and share one console. Keep the `xunit.v3.mtp-off` package: plain `xunit.v3` makes `dotnet test` fail unless `global.json` opts in to Microsoft.Testing.Platform

## Rules
- **Namespaces:** use `NumberGenerator` (tests: `NumberGenerator.Tests`). A namespace called `RandomNumberGenerator` hides .NET's class of that name and breaks the build. Ignore IDE hints to match the project name.
- **Randomness:** draw only with `System.Security.Cryptography.RandomNumberGenerator`, never `System.Random` or `% n`. For inclusive ranges call `NumberDrawer.GenerateInclusive`; a plain `maximum + 1` overflows at `int.MaxValue`.
- **Filtering:** redraw the whole set when it matches a pattern. Never swap out single numbers: that makes some combinations more likely than others.
- **Filter scope:** only Lotto and the main EuroJackpot numbers. Never the two Euro numbers: any pair counts as equal steps, so the redraw loop would never end.
- **Filter rules:** each can be switched on the filter screen and is not saved. All but "31 or lower" are on at every start. `ConsoleApp` holds the active rules and passes them to `NumberDrawer` and `PatternFilter`, which keep no state.
- **Changing a filter rule:** update its tests, the expected totals in the exhaustive tests, and the rule table and percentages in `README.md`. Work out new totals independently of `PatternFilter`; don't copy the number from a failing test.
- **Sets:** a set is all of a game's pools together. No set repeats within one request, and a repeat is redrawn whole.
- **Input:** read through `ConsoleInput.ReadInput`, which treats closed input as `exit`. Every prompt must accept `exit`; number prompts also accept `cancel`, which goes straight back to the menu.
- **Screen and exit:** use `ConsoleApp.ClearScreen` (`Console.Clear` throws when output is redirected). Pass an exit request back up to `ConsoleApp.Run`, which prints the closing message; don't call `Environment.Exit`.
- **Wording:** never suggest that filtering improves the odds of winning. It can only make sharing a prize less likely.
