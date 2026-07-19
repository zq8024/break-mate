namespace BreakMate.Core.Localization;

/// <summary>
/// Logical keys for every user-visible string. Using constants keeps the UI free of magic
/// strings and lets a test assert that both language bundles define exactly this set.
/// </summary>
public static class StringKeys
{
    public const string AppName = "app.name";

    // Tray menu
    public const string TrayBreakNow = "tray.breakNow";
    public const string TraySettings = "tray.settings";
    public const string TrayAbout = "tray.about";
    public const string TrayPause = "tray.pause";
    public const string TrayResume = "tray.resume";
    public const string TrayExit = "tray.exit";

    // About dialog
    public const string AboutTitle = "about.title";
    public const string AboutVersion = "about.version"; // format: {0} = version
    public const string AboutDescription = "about.description";

    // Pause submenu
    public const string TrayPause30m = "tray.pause.30m";
    public const string TrayPause1h = "tray.pause.1h";
    public const string TrayPause2h = "tray.pause.2h";
    public const string TrayPause3h = "tray.pause.3h";
    public const string TrayPause5h = "tray.pause.5h";

    // Tray tooltip
    public const string TrayTooltipActive = "tray.tooltip.active";
    public const string TrayTooltipPaused = "tray.tooltip.paused"; // format: {0} = remaining

    // Settings window
    public const string SettingsTitle = "settings.title";
    public const string SettingsReminderMinutes = "settings.reminderMinutes";
    public const string SettingsBreakDuration = "settings.breakDuration";
    public const string SettingsDoubleConfirm = "settings.doubleConfirm";
    public const string SettingsLanguage = "settings.language";
    public const string SettingsStartWithWindows = "settings.startWithWindows";
    public const string SettingsMinimize = "settings.minimize";
    public const string SettingsAddMinute = "settings.addMinute";
    public const string SettingsEmptyMinutesWarning = "settings.emptyMinutesWarning";

    // Language display names
    public const string LanguageEnglish = "language.en";
    public const string LanguageChinese = "language.zh";

    // Reminder window
    public const string ReminderTitle = "reminder.title";
    public const string ReminderHeading = "reminder.heading";
    public const string ReminderSkip = "reminder.skip";
    public const string ReminderRemaining = "reminder.remaining"; // format: {0} = mm:ss

    // Confirmation dialogs
    public const string ConfirmTitle = "confirm.title";
    public const string ConfirmSkipFirst = "confirm.skip.first";
    public const string ConfirmSkipSecond = "confirm.skip.second";
    public const string ConfirmOk = "confirm.ok";
    public const string ConfirmCancel = "confirm.cancel";

    /// <summary>Every defined key — used by the App to build menus and by tests to validate bundles.</summary>
    public static IReadOnlyList<string> All { get; } = new[]
    {
        AppName,
        TrayBreakNow, TraySettings, TrayAbout, TrayPause, TrayResume, TrayExit,
        AboutTitle, AboutVersion, AboutDescription,
        TrayPause30m, TrayPause1h, TrayPause2h, TrayPause3h, TrayPause5h,
        TrayTooltipActive, TrayTooltipPaused,
        SettingsTitle, SettingsReminderMinutes, SettingsBreakDuration, SettingsDoubleConfirm,
        SettingsLanguage, SettingsStartWithWindows, SettingsMinimize,
        SettingsAddMinute, SettingsEmptyMinutesWarning,
        LanguageEnglish, LanguageChinese,
        ReminderTitle, ReminderHeading, ReminderSkip, ReminderRemaining,
        ConfirmTitle, ConfirmSkipFirst, ConfirmSkipSecond, ConfirmOk, ConfirmCancel,
    };
}
