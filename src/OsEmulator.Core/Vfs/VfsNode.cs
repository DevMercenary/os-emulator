namespace OsEmulator.Core.Vfs;

/// <summary>
/// A node in the virtual file system: either a file with a string content,
/// or a directory with named children. <see cref="VfsNode"/>s form a tree
/// rooted at <see cref="IVirtualFileSystem.Root"/>.
///
/// The mutating methods are kept on the node itself so the VFS implementation
/// in <c>OsEmulator.Apps</c> can build trees without resorting to reflection.
/// </summary>
public sealed class VfsNode
{
    public string Name { get; }
    public bool IsDirectory { get; }
    public string? Content { get; private set; }
    public VfsNode? Parent { get; private set; }
    public Dictionary<string, VfsNode> Children { get; } = new(StringComparer.OrdinalIgnoreCase);

    private VfsNode(string name, bool isDirectory, string? content)
    {
        Name = name;
        IsDirectory = isDirectory;
        Content = content;
    }

    public static VfsNode Directory(string name) => new(name, isDirectory: true, content: null);
    public static VfsNode File(string name, string content) => new(name, isDirectory: false, content);

    public string Path =>
        Parent is null ? "/" : Parent.Path == "/" ? $"/{Name}" : $"{Parent.Path}/{Name}";

    public void Attach(VfsNode child)
    {
        ArgumentNullException.ThrowIfNull(child);
        child.Parent = this;
        Children[child.Name] = child;
    }

    public void Detach(string name) => Children.Remove(name);

    public void SetContent(string content) => Content = content;
}
