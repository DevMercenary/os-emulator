using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OsEmulator.Core.Vfs;

namespace OsEmulator.ViewModels;

/// <summary>
/// Tiny Notepad: open / edit / save plain-text files against the
/// shared <see cref="IVirtualFileSystem"/>.
/// </summary>
public sealed partial class NotepadViewModel(IVirtualFileSystem vfs) : AppViewModelBase
{
    [ObservableProperty]
    private string _content = string.Empty;

    [ObservableProperty]
    private string _currentPath = "/docs/untitled.txt";

    [ObservableProperty]
    private bool _isDirty;

    public override string Title => $"Notepad — {CurrentPath}{(IsDirty ? " *" : "")}";
    public override string Icon => "📝";

    partial void OnContentChanged(string value) => IsDirty = true;

    [RelayCommand]
    private void New()
    {
        Content = string.Empty;
        CurrentPath = "/docs/untitled.txt";
        IsDirty = false;
    }

    [RelayCommand]
    public void Open(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        var text = vfs.ReadFile(path);
        if (text is null) return;
        CurrentPath = path;
        Content = text;
        IsDirty = false;
    }

    [RelayCommand]
    private void Save()
    {
        vfs.WriteFile(CurrentPath, Content);
        IsDirty = false;
    }
}
