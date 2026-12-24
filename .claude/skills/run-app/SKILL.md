---
name: run-app
description: Run this console app with scripted input to check a change in the real app. Use after changing Program.cs, or when asked to run or try the app.
---

# Run the app with scripted input

The app reads one line per prompt, so pipe the input in. Always end with `exit`. From the repository root, in Bash:

```bash
dotnet build RandomNumberGenerator.sln
APP=RandomNumberGenerator/bin/Debug/net11.0/RandomNumberGenerator.exe
printf '3\n\nexit\n' | timeout 20 "$APP"; echo "exit code ${PIPESTATUS[1]}"
```

An empty line answers "Press Enter to return to the menu".

| Check | Input |
|---|---|
| Single number, 1 to 10 | `1\n1\n10\n\nexit\n` |
| Largest maximum | `1\n1\n2147483647\n\nexit\n` |
| Cancel goes straight to the menu | `1\ncancel\nexit\n` |
| EuroJackpot | `2\n\nexit\n` |
| Lotto | `3\n\nexit\n` |
| Exit at a number prompt | `1\nexit\n` |
| Closed input, no `exit` | `3\n` |

Every run should print "Application closed." and return exit code 0. Code 124 means the timeout ended a run that never finished.

Piped output skips screen clearing. To check clearing itself, run the app in a real console window.
