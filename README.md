# Codex Tutorial WinForms App (.NET Framework 4.8)

This repository contains a small Windows Forms application that is intentionally imperfect.
It is designed for practicing how to use Codex to inspect code, diagnose issues, and apply fixes.

## Project Overview

- Framework: `.NET Framework 4.8`
- UI: Windows Forms
- App: `CodexTutorialApp`
- Solution: `CodexTutorial.sln`

## What the App Does

- Accepts a user name, hours worked, and hourly rate.
- Generates a greeting message.
- Calculates pay from hours and rate.
- Shows output messages in a text area.

## Practice Scenarios

The app includes a few intentional logic bugs that still allow the project to build.
Suggested exercises:

1. Ask Codex to run the app and identify suspicious behavior.
2. Ask Codex to locate likely logic bugs in `MainForm.cs`.
3. Ask Codex to add tests around pay calculation (or extract logic into a testable class).
4. Ask Codex to fix all discovered bugs and explain each change.

## Build

From this folder:

```powershell
msbuild .\CodexTutorial.sln /p:Configuration=Debug
```

Or open `CodexTutorial.sln` in Visual Studio 2022 and build/run.
