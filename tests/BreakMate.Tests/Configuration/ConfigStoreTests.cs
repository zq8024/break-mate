using BreakMate.Core.Configuration;
using BreakMate.Tests.Fakes;
using Xunit;

namespace BreakMate.Tests.Configuration;

public class ConfigStoreTests
{
    private const string ExeDir = @"C:\app";
    private const string AppData = @"C:\Users\test\AppData\Roaming";
    private static readonly string RoamingPath = Path.Combine(AppData, "BreakMate", "config.json");
    private static readonly string PortablePath = Path.Combine(ExeDir, "config.json");

    private static ConfigStore CreateStore(FakeFileSystem fs)
    {
        var resolver = new ConfigPathResolver(fs, ExeDir, AppData);
        return new ConfigStore(fs, resolver);
    }

    [Fact] // AC-C1
    public void Load_MissingFile_CreatesAndWritesDefaults()
    {
        var fs = new FakeFileSystem();
        var store = CreateStore(fs);

        var config = store.Load();

        Assert.Equal(ConfigDefaults.ReminderMinutes, config.ReminderMinutes);
        Assert.True(fs.FileExists(RoamingPath));
        var written = ConfigJsonReader.Read(fs.ReadAllText(RoamingPath));
        Assert.Equal(new[] { 25, 55 }, written.ReminderMinutes);
    }

    [Theory] // AC-C2
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\n\t ")]
    public void Load_EmptyOrWhitespace_WritesDefaults_NoBackup(string content)
    {
        var fs = new FakeFileSystem();
        fs.Seed(RoamingPath, content);
        var store = CreateStore(fs);

        var config = store.Load();

        Assert.Equal(ConfigDefaults.BreakDurationMinutes, config.BreakDurationMinutes);
        Assert.False(fs.FileExists(RoamingPath + ConfigStore.BackupSuffix));
    }

    [Fact] // AC-C3
    public void Load_CorruptJson_BacksUpOriginalThenDefaults()
    {
        var fs = new FakeFileSystem();
        fs.Seed(RoamingPath, "{ this is not valid json ");
        var store = CreateStore(fs);

        var config = store.Load();

        Assert.Equal(ConfigDefaults.Language, config.Language);
        Assert.True(fs.FileExists(RoamingPath + ConfigStore.BackupSuffix));
        Assert.Equal("{ this is not valid json ", fs.ReadAllText(RoamingPath + ConfigStore.BackupSuffix));
    }

    [Fact] // AC-C4: per-field type tolerance (well-formed JSON, one bad field)
    public void Load_WrongFieldType_DefaultsOnlyThatField()
    {
        var fs = new FakeFileSystem();
        fs.Seed(RoamingPath, """
        {
          "reminderMinutes": [10, 40],
          "breakDurationMinutes": "oops",
          "skipRequiresDoubleConfirm": false,
          "language": "zh",
          "startWithWindows": false
        }
        """);
        var store = CreateStore(fs);

        var config = store.Load();

        Assert.Equal(new[] { 10, 40 }, config.ReminderMinutes);
        Assert.Equal(ConfigDefaults.BreakDurationMinutes, config.BreakDurationMinutes); // defaulted
        Assert.False(config.SkipRequiresDoubleConfirm);
        Assert.Equal("zh", config.Language);
        Assert.False(config.StartWithWindows);
    }

    [Fact] // AC-C4: missing field falls back to default
    public void Load_MissingField_UsesDefault()
    {
        var fs = new FakeFileSystem();
        fs.Seed(RoamingPath, """{ "language": "zh" }""");
        var store = CreateStore(fs);

        var config = store.Load();

        Assert.Equal("zh", config.Language);
        Assert.Equal(ConfigDefaults.ReminderMinutes, config.ReminderMinutes);
        Assert.Equal(ConfigDefaults.BreakDurationMinutes, config.BreakDurationMinutes);
    }

    [Fact] // AC-C6: atomic write — interrupted replace leaves original intact
    public void Save_InterruptedDuringReplace_LeavesOriginalUntouched()
    {
        var fs = new FakeFileSystem();
        var original = """{ "language": "zh", "breakDurationMinutes": 10 }""";
        fs.Seed(RoamingPath, original);
        var store = CreateStore(fs);
        fs.ThrowOnNextMove = true;

        Assert.Throws<IOException>(() => store.Save(ConfigDefaults.Create()));

        Assert.Equal(original, fs.ReadAllText(RoamingPath));
    }

    [Fact] // AC-C6: normal save round-trips
    public void Save_ThenLoad_RoundTrips()
    {
        var fs = new FakeFileSystem();
        var store = CreateStore(fs);
        var toSave = new BreakMateConfig
        {
            ReminderMinutes = new[] { 5, 45 },
            BreakDurationMinutes = 15,
            SkipRequiresDoubleConfirm = false,
            Language = "zh",
            StartWithWindows = false,
        };

        store.Save(toSave);
        var loaded = store.Load();

        Assert.Equal(new[] { 5, 45 }, loaded.ReminderMinutes);
        Assert.Equal(15, loaded.BreakDurationMinutes);
        Assert.False(loaded.SkipRequiresDoubleConfirm);
        Assert.Equal("zh", loaded.Language);
        Assert.False(loaded.StartWithWindows);
    }

    [Fact] // AC-C7: portable mode when exe-adjacent config.json exists (even empty)
    public void Resolve_ExeAdjacentConfig_ActivatesPortableMode()
    {
        var fs = new FakeFileSystem();
        fs.Seed(PortablePath, string.Empty); // zero-byte file is enough
        var resolver = new ConfigPathResolver(fs, ExeDir, AppData);

        var location = resolver.Resolve();

        Assert.True(location.IsPortable);
        Assert.Equal(PortablePath, location.Path);
    }

    [Fact] // DEFECT-1 regression: corrupt file in portable mode must stay portable
    public void Load_CorruptPortableConfig_WritesDefaultsBackToPortablePath_NotRoaming()
    {
        var fs = new FakeFileSystem();
        fs.Seed(PortablePath, "{ broken json");
        var store = CreateStore(fs);

        var config = store.Load();

        Assert.Equal(ConfigDefaults.Language, config.Language);
        // Defaults written back to the portable path; roaming path untouched.
        Assert.True(fs.FileExists(PortablePath));
        Assert.False(fs.FileExists(RoamingPath));
        // Original backed up next to the exe.
        Assert.True(fs.FileExists(PortablePath + ConfigStore.BackupSuffix));
        // The rewritten portable file is valid JSON with defaults, so portable mode persists.
        var reloaded = ConfigJsonReader.Read(fs.ReadAllText(PortablePath));
        Assert.Equal(ConfigDefaults.ReminderMinutes, reloaded.ReminderMinutes);
    }

    [Fact] // AC-C7: roaming mode when no exe-adjacent config
    public void Resolve_NoExeAdjacentConfig_UsesRoaming()
    {
        var fs = new FakeFileSystem();
        var resolver = new ConfigPathResolver(fs, ExeDir, AppData);

        var location = resolver.Resolve();

        Assert.False(location.IsPortable);
        Assert.Equal(RoamingPath, location.Path);
    }
}
