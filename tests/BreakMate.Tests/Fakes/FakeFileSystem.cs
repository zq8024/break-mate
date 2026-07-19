using BreakMate.Core.Platform;

namespace BreakMate.Tests.Fakes;

/// <summary>In-memory <see cref="IFileSystem"/> for deterministic config I/O tests.</summary>
public sealed class FakeFileSystem : IFileSystem
{
    private readonly Dictionary<string, string> _files = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>When set, the next call to <see cref="Move"/> throws to simulate an interruption.</summary>
    public bool ThrowOnNextMove { get; set; }

    public void Seed(string path, string contents) => _files[path] = contents;

    public bool FileExists(string path) => _files.ContainsKey(path);

    public string ReadAllText(string path) => _files[path];

    public void WriteAllText(string path, string contents) => _files[path] = contents;

    public void Move(string sourcePath, string destinationPath, bool overwrite)
    {
        if (ThrowOnNextMove)
        {
            ThrowOnNextMove = false;
            throw new IOException("Simulated interruption during move.");
        }

        if (!_files.TryGetValue(sourcePath, out var contents))
        {
            throw new FileNotFoundException(sourcePath);
        }

        if (_files.ContainsKey(destinationPath) && !overwrite)
        {
            throw new IOException($"Destination exists: {destinationPath}");
        }

        _files[destinationPath] = contents;
        _files.Remove(sourcePath);
    }

    public void Delete(string path) => _files.Remove(path);

    public void EnsureDirectoryForFile(string filePath)
    {
        // No directory tree to maintain in the in-memory model.
    }
}
