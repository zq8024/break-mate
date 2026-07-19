using BreakMate.Core.Platform;

namespace BreakMate.Core.Configuration;

/// <summary>
/// Portable-first path resolution: if a <c>config.json</c> already exists next to the
/// executable (its mere existence is enough — even a zero-byte file), that file is used
/// (portable mode). Otherwise the config lives under <c>%APPDATA%\BreakMate\config.json</c>.
/// </summary>
public sealed class ConfigPathResolver : IConfigPathResolver
{
    public const string ConfigFileName = "config.json";
    public const string AppFolderName = "BreakMate";

    private readonly IFileSystem _fileSystem;
    private readonly string _executableDirectory;
    private readonly string _appDataDirectory;

    public ConfigPathResolver(IFileSystem fileSystem, string executableDirectory, string appDataDirectory)
    {
        _fileSystem = fileSystem;
        _executableDirectory = executableDirectory;
        _appDataDirectory = appDataDirectory;
    }

    public ConfigLocation Resolve()
    {
        var portablePath = Path.Combine(_executableDirectory, ConfigFileName);
        if (_fileSystem.FileExists(portablePath))
        {
            return new ConfigLocation(portablePath, IsPortable: true);
        }

        var roamingPath = Path.Combine(_appDataDirectory, AppFolderName, ConfigFileName);
        return new ConfigLocation(roamingPath, IsPortable: false);
    }
}
