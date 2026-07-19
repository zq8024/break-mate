# CLAUDE.md

Guidance for Claude Code working in this repository.

BreakMate is a Windows system-tray break reminder on **.NET 10 WinForms**. Behavior spec: `doc/Requirement.cn.md` (authoritative, Chinese) / `doc/Requirement.md` (English).

## Structure

`BreakMate.slnx` (run `dotnet` from the repo root, no path):
- `src/BreakMate.Core` — headless, unit-tested logic (scheduling, timing, config, localization). Platform access is via interfaces; i18n JSON under `Resources/i18n/`.
- `src/BreakMate.App` — WinForms shell; `Platform/` implements the Core interfaces.
- `tests/BreakMate.Tests` — xUnit.

## Commands

```powershell
dotnet build
dotnet test
dotnet run --project src/BreakMate.App
dotnet publish src/BreakMate.App -c Release -r win-x64 --self-contained -o publish  # single exe
```

## Conventions

- Core is UI-free and time-pure — no `DateTime.Now`, `Stopwatch`, `File.*`, registry, or Win32; use the interfaces in `App/Platform`. Reminder matching uses the wall clock, the countdown the monotonic clock.
- A new visible string = a `StringKeys` key + entries in both `Resources/i18n/*.json` (a test enforces this).

## Authoring rules

- **English only** for code, comments, and commit messages; the sole exception is display copy in the i18n bundles.
- **No AI attribution in commit messages.**
