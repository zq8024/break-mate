namespace BreakMate.Core.Platform;

/// <summary>
/// Minimal file-system abstraction so configuration I/O (including atomic writes and
/// portable-mode detection) can be unit-tested without touching the real disk.
/// </summary>
public interface IFileSystem
{
    bool FileExists(string path);

    string ReadAllText(string path);

    void WriteAllText(string path, string contents);

    /// <summary>Moves <paramref name="sourcePath"/> to <paramref name="destinationPath"/>, overwriting when requested.</summary>
    void Move(string sourcePath, string destinationPath, bool overwrite);

    void Delete(string path);

    /// <summary>Ensures the parent directory of <paramref name="filePath"/> exists.</summary>
    void EnsureDirectoryForFile(string filePath);
}
