# BreakMate — Scheduled Break Reminder

> English translation of `Requirement.cn.md`. The Chinese document is authoritative if the two ever diverge.

## 1. Overview

BreakMate is a lightweight, tray-resident break reminder. At the minutes-of-the-hour the user configures, it pops up a break reminder and counts down.

### Background & design philosophy

The author is a mostly-solo remote worker. Using tools like Workrave and stretchly surfaced a fundamental problem: **they treat keyboard/mouse activity as the timing start point (activity-driven)**, so the start time floats; in a remote setup that activity monitoring sometimes fails, which resets the work timer and lets you work far too long without noticing — and time itself starts to feel chaotic.

BreakMate deliberately takes the opposite model — **wall-clock aligned, activity-independent**:

- **Wall-clock driven, not activity driven**: reminders are anchored to fixed minutes past the hour (e.g. :25, :55) and fire purely when the system wall clock reaches that minute, with **no dependence on keyboard/mouse activity**. The start point is fixed and predictable, never reset by failed monitoring.
- **Align work state to the hour / half-hour**: build on the Pomodoro technique, but align work and rest to a fixed cadence rather than timing each stretch from some activity event.
- **Tolerant Pomodoro — interruptions are expected**: real work gets interrupted constantly, and rigidly copying strict Pomodoro breeds frustration and is hard to sustain. BreakMate's stance is to accept interruption as normal: rest when you need to, then **re-align automatically at the next aligned slot (the next half-hour)**. A fixed wall-clock cadence supports this by design — miss one, and the next reminder minute still fires on time.

> This philosophy is an explicit design constraint: **do not introduce any "reset the timer on keyboard/mouse activity" mechanism** — that is precisely the pain point this tool exists to avoid.

### Tech stack
- **Runtime**: .NET 10 (Windows desktop app, WinForms)
- **Target**: Windows (`net10.0-windows`, `<UseWindowsForms>true</UseWindowsForms>`)
- Tray-resident (`NotifyIcon`), single instance
- **DPI awareness**: PerMonitorV2 (declared in `app.manifest` / csproj) so windows stay crisp on high-DPI displays

---

## 2. Core features

### 1. Multiple reminder times
- Reminders are set by **minute** and repeat every hour
- Add / remove multiple times
- **Default reminder minutes: 25, 55**
- **Validation**:
  - Integers in range 0–59
  - Auto de-duplicated and sorted ascending (e.g. `[25, 25]` → `[25]`)
  - Empty list is allowed = never remind (the settings UI must show a clear warning)
  - **Maximum 4 entries**
- **How to add in the settings UI**: pick a minute from a dropdown (**0–55, step 5**); **minutes already added are excluded from the dropdown**; each added minute is shown as a removable chip (with an `✕`); the add control is disabled once the 4-entry limit is reached

#### Timing model
- **Trigger check**: aligned to whole minutes on the system wall clock, decide whether **the current minute matches one of the reminder minutes** (e.g. with the list 25, 55, it fires when the clock reaches XX:25 or XX:55). Each minute fires **at most once per hour** (de-duplicated, independent of the polling rate)
- **Startup behavior**: on launch, **do not back-fill** reminder points that already passed; only wait for the next upcoming reminder minute (avoids a popup right after boot)
- **Countdown clock source**: use a **monotonic clock** (`Stopwatch` / `Environment.TickCount64`), unaffected by system clock changes / NTP correction / time zone / DST
- **Sleep / wake**: after waking, re-evaluate against the current time; do not back-fill points missed while asleep

### 2. Break countdown
- The countdown starts automatically when the reminder appears, **default 5 minutes**
- The reminder window closes automatically when the countdown ends
- Break length is adjustable in settings (**5 / 10 / 15 / 20 / 30 minutes**, fixed dropdown)

#### Reminder window
- **Top-most, no lock**: the window is top-most (TopMost); it **does not disable keyboard/mouse and does not lock the screen** — the user can switch away
- **Size & position**: **80% of the primary monitor's work area (80% of width and height)**, centered on the primary monitor (single window, not repeated on every screen)
- **Style**: dark teal background with light text; a break message on top, a smaller countdown below it; a centered "Skip break" button at the bottom (borderless by default, highlights on hover)
- Changing settings during the countdown **does not affect** the countdown in progress (takes effect next time)

#### Full-screen / Do-Not-Disturb detection (defer)
- If, at the reminder time, any of the following is detected, **defer this reminder** (rather than dropping it):
  - full-screen D3D app / game, presentation mode, or system Focus Assist (DND) on
  - detection via `SHQueryUserNotificationState` (`QUNS_BUSY` / `QUNS_RUNNING_D3D_FULL_SCREEN` / `QUNS_PRESENTATION_MODE`)
- **Defer policy**: postpone until the busy/DND state ends, then show this reminder

### 3. Skip break
- The reminder window offers a **[Skip break]** button (to avoid confusion with the "Cancel" in the confirmation dialog)
- Clicking it prompts: `Are you sure you want to skip this break?`
  - **OK** → close the window and wait for the next reminder point
  - **Cancel** → return to the reminder window, countdown continues
- **Double confirmation (on by default, can be turned off in settings)**:
  - When on, two consecutive confirmations are required to skip:
    1. First: `Are you sure you want to skip this break?`
    2. Second: `Rest matters — do you really want to skip?`
  - Clicking **Cancel** at either step returns to the reminder window, countdown continues
- **The countdown pauses while any confirmation dialog is open**; on returning it resumes from where it paused (not reset)

---

## 3. System tray

| Action | Behavior |
|--------|----------|
| Left click | Open the settings window (bring to front if already open) |
| Right click | Menu: Settings / Pause / Exit |

- **Pause submenu**: right-click "Pause" expands a submenu to choose a duration: 30 min / 1 hour / 2 hours / 3 hours / 5 hours
- **While paused**: the menu "Pause" item becomes "Resume"; the pause can be ended early manually
- **Icon recovery**: if Explorer crashes/restarts (`TaskbarCreated` message), re-register the tray icon

---

## 4. Settings window

> Fixed-width window (860px), flat two-column layout (right-aligned labels + controls); two buttons in the bottom-right: [Test reminder] and [Minimize]

| Setting | Description |
|---------|-------------|
| Reminder minutes | Added minutes shown as chips; add via dropdown (0–55, step 5, excluding already-added), **max 4**, **default 25, 55** |
| Break duration | Countdown minutes, dropdown: 5 / 10 / 15 / 20 / 30 (default 5) |
| Require second confirmation to skip | Toggle, **on by default** |
| Language | UI language: English / 简体中文 (dropdown shows each language's native name, **default English**) |
| Start with Windows | Launch on system startup |
| Test reminder | [Test reminder] button — immediately shows the reminder window for preview |
| Minimize | [Minimize] button — hides to the tray |

- Keyboard accessibility: Tab navigation; Esc = hide to tray

---

## 5. Multi-language support

- The UI supports **English** and **Simplified Chinese**
- **Default language is English**
- Language can be switched in settings; the UI refreshes text live (no restart required)
  - "Live refresh" covers: tray menu, tray tooltip, settings window, and **any currently-open** reminder / confirmation windows
- The language choice is persisted to the config file
- All visible text (tray menu, settings, reminder window, confirmation dialogs, tooltip, etc.) must be fully translated
- **Implementation**: strings are externalized as embedded JSON language packs (`en.json` / `zh-Hans.json`)
- The language dropdown shows each language's **native name** (English / 简体中文), independent of the current UI language
- An invalid `language` value falls back to the default `en`

---

## 6. Pause mechanism

- All reminders are suppressed while paused
- The tray icon turns gray (a grayscale icon rendered at runtime for the current DPI)
- Hovering shows the remaining pause time
- The pause ends automatically; it can also be ended early via the "Resume" menu item

---

## 7. Program rules

- On launch, only the tray icon is shown — no main window
- Closing the settings window ≠ exiting the program
- Only the right-click menu **[Exit]** truly ends the program
- **Single instance**: detected via a named Mutex; on a duplicate launch, the second instance signals the existing instance to surface (bring to front) its settings window, then exits — it does not exit silently

---

## 8. Config file (JSON)

- **Storage strategy (portable-first probe)**:
  - Default: `%APPDATA%\BreakMate\config.json`
  - Portable mode is used **only when a `config.json` already exists next to the executable** (read/write that adjacent file)
  - The probe checks only **file existence** — even an empty file triggers portable mode (drop an empty `config.json` to enable portable)
- **Fault tolerance**:
  - Missing file → create with defaults
  - **Empty / whitespace-only → treated as no content: use defaults and write back the full default config (no backup)**
  - Corrupt / invalid JSON → back up the original, then fall back to defaults
  - Missing field / wrong type → per-field fallback to default
  - Writes use "write temp file then atomic replace" to avoid corruption from an interrupted write

```json
{
  "reminderMinutes": [25, 55],
  "breakDurationMinutes": 5,
  "skipRequiresDoubleConfirm": true,
  "language": "en",
  "startWithWindows": true
}
```

> - `reminderMinutes`: integers 0–59, de-duplicated and sorted, **max 4 entries**
> - `breakDurationMinutes`: 5 / 10 / 15 / 20 / 30
> - `language`: `"en"` (English, default) / `"zh"` (Chinese)
> - Pause duration is not persisted: chosen each time from the tray "Pause" submenu (30 / 60 / 120 / 180 / 300 minutes)

---

## 9. Start with Windows

- Implemented by writing `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` (per-user, no admin required)
- **Path self-heal**: on every launch, overwrite that registry value with the current `Environment.ProcessPath`, fixing "autostart broken after the program folder was moved"
- Removing the value when start-with-Windows is turned off

---

## 10. Non-functional requirements

- **Performance**: near-0% CPU when idle, minimal memory; fast from launch to the tray icon appearing
- **Multi-monitor / DPI**: PerMonitorV2 aware; the reminder window is centered on the primary monitor and lays out correctly at each scale (125% / 150% / 200%)
- **Accessibility**: keyboard operable (Tab / Enter / Esc), supports high-contrast themes
- **Localization completeness**: strings externalized (embedded JSON language packs `en.json` / `zh-Hans.json`), no hard-coded visible text
