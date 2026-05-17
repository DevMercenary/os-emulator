using FluentAssertions;
using OsEmulator.Apps.Vfs;
using OsEmulator.Core.Vfs;
using Xunit;

namespace OsEmulator.Tests;

public sealed class VfsTests
{
    [Fact]
    public void WriteFile_then_ReadFile_round_trips()
    {
        var vfs = new InMemoryVfs();
        vfs.WriteFile("/docs/hello.txt", "world");
        vfs.ReadFile("/docs/hello.txt").Should().Be("world");
    }

    [Fact]
    public void WriteFile_creates_parent_directories()
    {
        var vfs = new InMemoryVfs();
        vfs.WriteFile("/a/b/c/x.txt", "x");
        vfs.Exists("/a/b/c").Should().BeTrue();
        vfs.Get("/a/b/c")!.IsDirectory.Should().BeTrue();
    }

    [Fact]
    public void WriteFile_updates_existing_content()
    {
        var vfs = new InMemoryVfs();
        vfs.WriteFile("/a.txt", "one");
        vfs.WriteFile("/a.txt", "two");
        vfs.ReadFile("/a.txt").Should().Be("two");
    }

    [Fact]
    public void Delete_removes_node_and_fires_event()
    {
        var vfs = new InMemoryVfs();
        vfs.WriteFile("/a.txt", "x");
        var events = new List<VfsChange>();
        vfs.Changed += events.Add;

        vfs.Delete("/a.txt").Should().BeTrue();
        vfs.Exists("/a.txt").Should().BeFalse();
        events.Should().ContainSingle().Which.Should().BeOfType<VfsChange.Deleted>();
    }

    [Fact]
    public void Get_on_missing_path_returns_null()
    {
        var vfs = new InMemoryVfs();
        vfs.Get("/no/such/place").Should().BeNull();
    }

    [Fact]
    public void Path_is_computed_from_parent_chain()
    {
        var vfs = new InMemoryVfs();
        var dir = vfs.CreateDirectory("/a/b/c");
        dir.Path.Should().Be("/a/b/c");
    }
}
