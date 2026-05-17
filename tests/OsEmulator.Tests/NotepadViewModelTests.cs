using FluentAssertions;
using OsEmulator.Apps.Vfs;
using OsEmulator.ViewModels;
using Xunit;

namespace OsEmulator.Tests;

public sealed class NotepadViewModelTests
{
    [Fact]
    public void Save_writes_content_to_vfs()
    {
        var vfs = new InMemoryVfs();
        var vm = new NotepadViewModel(vfs)
        {
            CurrentPath = "/note.txt",
            Content = "hello",
        };
        vm.SaveCommand.Execute(null);

        vfs.ReadFile("/note.txt").Should().Be("hello");
        vm.IsDirty.Should().BeFalse();
    }

    [Fact]
    public void Open_loads_content_from_vfs()
    {
        var vfs = new InMemoryVfs();
        vfs.WriteFile("/note.txt", "loaded");
        var vm = new NotepadViewModel(vfs);

        vm.OpenCommand.Execute("/note.txt");

        vm.Content.Should().Be("loaded");
        vm.CurrentPath.Should().Be("/note.txt");
        vm.IsDirty.Should().BeFalse();
    }

    [Fact]
    public void Editing_marks_dirty()
    {
        var vm = new NotepadViewModel(new InMemoryVfs());
        vm.Content = "edit";
        vm.IsDirty.Should().BeTrue();
    }
}
