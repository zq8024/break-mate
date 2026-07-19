namespace BreakMate.Core.Configuration;

/// <summary>Resolves where the config file lives and whether portable mode is active.</summary>
public interface IConfigPathResolver
{
    /// <summary>Resolves the effective config path and portable flag for the current environment.</summary>
    ConfigLocation Resolve();
}

/// <summary>The resolved config file path plus whether portable mode is in effect.</summary>
/// <param name="Path">Absolute path to the config file.</param>
/// <param name="IsPortable">True when the exe-adjacent config file is used.</param>
public readonly record struct ConfigLocation(string Path, bool IsPortable);
