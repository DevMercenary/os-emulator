using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OsEmulator.Core.Vfs;
using OsEmulator.Core.Windows;

namespace OsEmulator.ViewModels;

/// <summary>
/// Tree view of the VFS. Double-clicking a file fires
/// <see cref="OpenFileCommand"/>, which opens it in a fresh Notepad window —
/// a small demonstration of cross-VM coordination via <see cref="IWindowManager"/>.
/// </summary>
public sealed partial class FileExplorerViewModel : AppViewModelBase
{
    private readonly IVirtualFileSystem _vfs;
    private readonly IWindowManager _windows;
    private readonly IServiceProvider _services;

    public ObservableCollection<FsItem> Items { get; } = [];

    public override string Title => "Files";
    public override string Icon => "📁";

    public FileExplorerViewModel(IVirtualFileSystem vfs, IWindowManager windows, IServiceProvider services)
    {
        _vfs = vfs;
        _windows = windows;
        _services = services;
        _vfs.Changed += _ => Refresh();
        Refresh();
    }

    [RelayCommand]
    private void OpenFile(FsItem? item)
    {
        if (item is null || item.IsDirectory) return;
        var notepad = (NotepadViewModel)_services.GetService(typeof(NotepadViewModel))!;
        notepad.Open(item.Path);
        _windows.Open(notepad);
    }

    public void Refresh()
    {
        Items.Clear();
        Populate(_vfs.Root, depth: 0);
    }

    private void Populate(VfsNode node, int depth)
    {
        foreach (var child in node.Children.Values
                     .OrderBy(c => !c.IsDirectory)
                     .ThenBy(c => c.Name, StringComparer.Ordinal))
        {
            Items.Add(new FsItem(child.Path, child.Name, child.IsDirectory, depth));
            if (child.IsDirectory)
            {
                Populate(child, depth + 1);
            }
        }
    }
}

public sealed record FsItem(string Path, string Name, bool IsDirectory, int Depth)
{
    public string Display => $"{new string(' ', Depth * 2)}{(IsDirectory ? "📁" : "📄")} {Name}";
}
