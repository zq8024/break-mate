namespace BreakMate.Core.Platform;

/// <summary>
/// Manages the "run at Windows startup" setting (per-user, no admin). Implemented over the
/// HKCU Run registry key in production.
/// </summary>
public interface IStartupRegistry
{
    /// <summary>True when the app is currently registered to start with Windows.</summary>
    bool IsEnabled();

    /// <summary>
    /// Applies the setting: when enabled, (re)writes the run entry with
    /// <paramref name="executablePath"/> — overwriting any stale path (self-heal); when disabled,
    /// removes the entry.
    /// </summary>
    void Apply(bool enabled, string executablePath);
}
