namespace OsEmulator.Core.Vfs;

/// <summary>
/// Abstract virtual file system shared by all in-shell apps. Paths use the
/// forward-slash convention regardless of host OS.
/// </summary>
public interface IVirtualFileSystem
{
    VfsNode Root { get; }

    bool Exists(string path);
    VfsNode? Get(string path);

    VfsNode CreateDirectory(string path);
    VfsNode WriteFile(string path, string content);
    string? ReadFile(string path);
    bool Delete(string path);

    event Action<VfsChange>? Changed;
}

/// <summary>Discriminated union of VFS change events.</summary>
public abstract record VfsChange(string Path)
{
    public sealed record Created(string Path, bool IsDirectory) : VfsChange(Path);
    public sealed record Updated(string Path) : VfsChange(Path);
    public sealed record Deleted(string Path) : VfsChange(Path);
}
