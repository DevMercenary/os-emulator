using OsEmulator.Core.Vfs;

namespace OsEmulator.Apps.Vfs;

public sealed class InMemoryVfs : IVirtualFileSystem
{
    public VfsNode Root { get; }

    public event Action<VfsChange>? Changed;

    public InMemoryVfs()
    {
        Root = VfsNode.Directory("");
        // Seed a few directories so the explorer never starts empty.
        CreateDirectory("/docs");
        CreateDirectory("/scripts");
        WriteFile("/docs/welcome.txt",
            "Welcome to OS Emulator.\n\nOpen Notepad to edit me, Terminal to ls and File Explorer to browse.");
    }

    public bool Exists(string path) => Get(path) is not null;

    public VfsNode? Get(string path)
    {
        if (path == "/" || string.IsNullOrEmpty(path)) return Root;

        var current = Root;
        foreach (var part in Split(path))
        {
            if (!current.Children.TryGetValue(part, out var child)) return null;
            current = child;
        }
        return current;
    }

    public VfsNode CreateDirectory(string path)
    {
        var parts = Split(path);
        var current = Root;
        foreach (var part in parts)
        {
            if (!current.Children.TryGetValue(part, out var child))
            {
                child = VfsNode.Directory(part);
                current.Attach(child);
                Changed?.Invoke(new VfsChange.Created(child.Path, IsDirectory: true));
            }
            current = child;
        }
        return current;
    }

    public VfsNode WriteFile(string path, string content)
    {
        var parts = Split(path);
        if (parts.Length == 0)
        {
            throw new ArgumentException("Cannot write to the root.", nameof(path));
        }

        var parent = Root;
        for (var i = 0; i < parts.Length - 1; i++)
        {
            if (!parent.Children.TryGetValue(parts[i], out var child))
            {
                child = VfsNode.Directory(parts[i]);
                parent.Attach(child);
                Changed?.Invoke(new VfsChange.Created(child.Path, IsDirectory: true));
            }
            parent = child;
        }

        var name = parts[^1];
        if (parent.Children.TryGetValue(name, out var existing) && !existing.IsDirectory)
        {
            existing.SetContent(content);
            Changed?.Invoke(new VfsChange.Updated(existing.Path));
            return existing;
        }

        var file = VfsNode.File(name, content);
        parent.Attach(file);
        Changed?.Invoke(new VfsChange.Created(file.Path, IsDirectory: false));
        return file;
    }

    public string? ReadFile(string path) =>
        Get(path) is { IsDirectory: false } node ? node.Content : null;

    public bool Delete(string path)
    {
        var node = Get(path);
        if (node is null || node.Parent is null) return false;
        node.Parent.Detach(node.Name);
        Changed?.Invoke(new VfsChange.Deleted(path));
        return true;
    }

    private static string[] Split(string path) =>
        path.Split('/', StringSplitOptions.RemoveEmptyEntries);
}
