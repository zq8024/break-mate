using System.Text.Json;
using BreakMate.Core.Platform;

namespace BreakMate.Core.Configuration;

/// <summary>
/// Loads and saves <see cref="BreakMateConfig"/> with these fault-tolerance rules:
/// <list type="bullet">
///   <item>Missing file: create defaults and write them.</item>
///   <item>Empty / whitespace: treat as no content, write back full defaults, no backup.</item>
///   <item>Corrupt (malformed) JSON: back up the original, then fall back to defaults.</item>
///   <item>Missing field / wrong type: per-field fallback to default.</item>
/// </list>
/// Saves use write-temp-then-atomic-replace to avoid corruption on interruption.
/// </summary>
public sealed class ConfigStore
{
    /// <summary>Suffix appended to the config path for the transient write file.</summary>
    public const string TempSuffix = ".tmp";

    /// <summary>Suffix appended to the config path when backing up a corrupt file.</summary>
    public const string BackupSuffix = ".bak";

    private static readonly JsonSerializerOptions WriteOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly IFileSystem _fileSystem;
    private readonly IConfigPathResolver _pathResolver;

    public ConfigStore(IFileSystem fileSystem, IConfigPathResolver pathResolver)
    {
        _fileSystem = fileSystem;
        _pathResolver = pathResolver;
    }

    /// <summary>Loads the configuration, applying the fault-tolerance rules described above.</summary>
    public BreakMateConfig Load()
    {
        // Resolve the path once. Every write-back below targets this same path so that a corrupt
        // portable file (which we rename to .bak) does not flip the resolver back to roaming mode.
        var path = _pathResolver.Resolve().Path;

        if (!_fileSystem.FileExists(path))
        {
            return WriteDefaultsTo(path);
        }

        var text = _fileSystem.ReadAllText(path);

        if (string.IsNullOrWhiteSpace(text))
        {
            // Empty / whitespace: no content — write back defaults, no backup.
            return WriteDefaultsTo(path);
        }

        BreakMateConfig parsed;
        try
        {
            parsed = ConfigJsonReader.Read(text);
        }
        catch (JsonException)
        {
            // Malformed JSON: back up the original, then fall back to defaults (same location).
            BackupCorruptFile(path);
            return WriteDefaultsTo(path);
        }

        return ConfigValidator.Normalize(parsed);
    }

    /// <summary>Serializes and saves the config via write-temp-then-atomic-replace.</summary>
    public void Save(BreakMateConfig config) => SaveTo(_pathResolver.Resolve().Path, config);

    private BreakMateConfig WriteDefaultsTo(string path)
    {
        var defaults = ConfigDefaults.Create();
        SaveTo(path, defaults);
        return defaults;
    }

    private void SaveTo(string path, BreakMateConfig config)
    {
        var tempPath = path + TempSuffix;

        var normalized = ConfigValidator.Normalize(config);
        var json = JsonSerializer.Serialize(normalized, WriteOptions);

        _fileSystem.EnsureDirectoryForFile(path);
        _fileSystem.WriteAllText(tempPath, json);
        // Atomic replace: the destination is only touched by this single move, so an
        // interruption before it leaves the original file intact.
        _fileSystem.Move(tempPath, path, overwrite: true);
    }

    private void BackupCorruptFile(string path)
    {
        var backupPath = path + BackupSuffix;
        _fileSystem.Move(path, backupPath, overwrite: true);
    }
}
