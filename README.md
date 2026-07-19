# BreakMate

**A lightweight, native Windows break reminder that keeps you on a wall-clock rhythm — no Electron, no activity tracking.**

![BreakMate reminder](assets/reminder.png)

BreakMate lives in the system tray and, at the fixed minutes past the hour you choose (e.g. `:25` and `:55`), pops up a full-screen break and counts it down. It ships as a single self-contained `.exe` on **.NET 10 WinForms** — tens of MB, not a bundled Chromium runtime.

## Why BreakMate

Tools like **Workrave** and **stretchly** are *activity-driven*: they start the timer from keyboard/mouse activity, so the start point floats. In a remote-work setup that activity monitoring sometimes fails — silently resetting the timer and letting you work far too long — and time starts to feel chaotic.

BreakMate takes the opposite model: **wall-clock aligned and activity-independent**. Reminders fire at fixed minutes past the hour by the system clock alone, never reset by activity. It's built for a **tolerant Pomodoro** — align work to the hour/half-hour, accept that interruptions are normal, and re-align at the next slot instead of restarting a strict timer. Miss one break and the next still arrives on time.

| | Activity-driven (Workrave, stretchly) | BreakMate |
|---|---|---|
| Timer start | Floats with keyboard/mouse activity | Fixed minutes past the hour |
| If monitoring fails | Timer resets → overwork | Unaffected — the wall clock doesn't care |
| After an interruption | Restart / drift | Re-align at the next half-hour |
| Runtime | Electron (Chromium) | Native .NET WinForms, single exe |

## Features

- Up to 4 reminder times per hour (default `:25` and `:55`), each shown as a removable chip
- Adjustable break length (5–30 min); skip with optional double-confirm; tray pause (30 min – 5 h)
- Defers a due reminder while you're in a full-screen app/game or have Focus Assist (Do Not Disturb) on
- Live English / 简体中文 switch; start-with-Windows; portable or roaming config
- Break countdown runs on a monotonic clock, so NTP/DST/manual clock changes never distort it

## Screenshots

| Settings | About |
|---|---|
| ![settings](assets/settings.png) | ![about](assets/about.png) |

## Build & run

Requires the .NET 10 SDK. Build/test/run/publish commands are in [`CLAUDE.md`](CLAUDE.md#commands).

The app starts to the tray only — left-click for settings, right-click for the menu; only **Exit** quits.

## Configuration

JSON at `%APPDATA%\BreakMate\config.json`, or a `config.json` next to the exe for portable mode.

```json
{
  "reminderMinutes": [25, 55],
  "breakDurationMinutes": 5,
  "skipRequiresDoubleConfirm": true,
  "language": "en",
  "startWithWindows": true
}
```

Full spec: `doc/Requirement.cn.md` (中文) / `doc/Requirement.md` (English).
