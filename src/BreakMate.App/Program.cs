namespace BreakMate.App;

internal static class Program
{
    /// <summary>
    /// Entry point. Enforces a single instance, then runs the tray application context.
    /// Startup shows only the tray icon — no main window.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var guard = SingleInstanceGuard.Acquire();
        if (!guard.IsFirstInstance)
        {
            // Another instance is running: ask it to surface its settings window, then exit.
            guard.SignalExistingInstance();
            return;
        }

        using var context = new BreakMateApplicationContext();
        // Subscribe before listening so a signal from a racing second instance during startup
        // is not consumed by the auto-reset event with no handler attached.
        context.AttachSingleInstanceSignal(guard);
        guard.StartListening();
        Application.Run(context);
    }
}
