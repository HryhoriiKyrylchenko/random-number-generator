---
name: run-app
description: Run this console app with scripted input to check a change in the real app. Use after changing the app code, or when asked to run or try the app.
---

# Run the app with scripted input

The app reads one line per prompt, so pipe the input in. Always end with `exit`. From the repository root, in Bash:

```bash
dotnet build RandomNumberGenerator.sln
APP=RandomNumberGenerator/bin/Debug/net11.0/RandomNumberGenerator.exe
printf '3\n\n\nexit\n' | timeout 20 "$APP"; echo "exit code ${PIPESTATUS[1]}"
```

An empty line answers "Press Enter to return to the menu".

| Check | Input |
|---|---|
| Single number, 1 to 10 | `1\n1\n10\n\nexit\n` |
| Largest maximum | `1\n1\n2147483647\n\nexit\n` |
| Cancel goes straight to the menu | `1\ncancel\nexit\n` |
| EuroJackpot, one set (Enter) | `2\n\n\nexit\n` |
| Lotto, one set (Enter) | `3\n\n\nexit\n` |
| EuroJackpot, several sets | `2\n3\n\nexit\n` |
| Lotto, several sets | `3\n100\n\nexit\n` |
| Invalid set count, then a valid one | `3\n0\n101\nabc\n2\n\nexit\n` |
| All filter rules off, then draw | `4\n9\n\n3\n100\n\nexit\n` |
| Rule 7 on, then draw | `4\n7\ncancel\n3\n100\n\nexit\n` |
| One rule off and on again | `4\n1\n1\n\nexit\n` |
| All rules off, on again, then draw | `4\n9\n8\n\n3\n\n\nexit\n` |
| Invalid filter choices, then back | `4\n0\n10\nabc\n\nexit\n` |
| Exit at the filter screen | `4\nexit\n` |
| Closed input at the filter screen | `4\n` |
| Cancel at the set count prompt | `3\ncancel\nexit\n` |
| Exit at the set count prompt | `2\nexit\n` |
| Exit at a number prompt | `1\nexit\n` |
| Closed input, no `exit` | `3\n` |

Every run should print "Application closed." and return exit code 0. Code 124 means the timeout ended a run that never finished.

Piped output skips screen clearing. To check clearing itself, run the app in a real console window.
