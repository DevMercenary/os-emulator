using OsEmulator.Core.Vfs;

namespace OsEmulator.Core.Terminal;

/// <summary>
/// A handler for a single terminal command (e.g. <c>ls</c>, <c>cat</c>).
/// Handlers are stateless; the <see cref="TerminalContext"/> carries the
/// per-session current directory and a reference to the VFS.
/// </summary>
public interface ICommandHandler
{
    string Name { get; }
    string Description { get; }
    Task<string> ExecuteAsync(TerminalContext context, IReadOnlyList<string> args, CancellationToken ct);
}

public sealed class TerminalContext(IVirtualFileSystem vfs)
{
    public IVirtualFileSystem Vfs { get; } = vfs;
    public string Cwd { get; set; } = "/";

    /// <summary>Resolve a possibly-relative path against the current directory.</summary>
    public string Resolve(string path)
    {
        if (string.IsNullOrEmpty(path)) return Cwd;
        if (path.StartsWith('/')) return Normalize(path);
        var combined = Cwd.TrimEnd('/') + "/" + path.TrimStart('/');
        return Normalize(combined);
    }

    private static string Normalize(string path)
    {
        var parts = new Stack<string>();
        foreach (var part in path.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".") continue;
            if (part == "..") { if (parts.Count > 0) parts.Pop(); continue; }
            parts.Push(part);
        }
        return "/" + string.Join('/', parts.Reverse());
    }
}
