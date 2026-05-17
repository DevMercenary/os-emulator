using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OsEmulator.Core.Apps;
using OsEmulator.Core.Windows;

namespace OsEmulator.ViewModels;

/// <summary>
/// Root view-model. Exposes the list of currently-open windows and the
/// "launcher" commands that open new instances of the available apps.
/// Lives for the lifetime of the application.
/// </summary>
public sealed partial class DesktopViewModel : ObservableObject
{
    private readonly IWindowManager _windows;
    private readonly IServiceProvider _services;

    public ObservableCollection<IAppViewModel> Windows { get; } = [];
    public ObservableCollection<DesktopIcon> Icons { get; } = [];

    [ObservableProperty]
    private bool _isDarkTheme = true;

    public DesktopViewModel(IWindowManager windows, IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(windows);
        ArgumentNullException.ThrowIfNull(services);
        _windows = windows;
        _services = services;
        _windows.WindowsChanged += SyncWindows;

        Icons.Add(new DesktopIcon("Notepad", "📝", OpenNotepadCommand));
        Icons.Add(new DesktopIcon("Terminal", "🖥", OpenTerminalCommand));
        Icons.Add(new DesktopIcon("Files", "📁", OpenFilesCommand));
    }

    [RelayCommand]
    private void OpenNotepad() =>
        _windows.Open((NotepadViewModel)_services.GetService(typeof(NotepadViewModel))!);

    [RelayCommand]
    private void OpenTerminal() =>
        _windows.Open((TerminalViewModel)_services.GetService(typeof(TerminalViewModel))!);

    [RelayCommand]
    private void OpenFiles() =>
        _windows.Open((FileExplorerViewModel)_services.GetService(typeof(FileExplorerViewModel))!);

    [RelayCommand]
    private void CloseWindow(IAppViewModel? app)
    {
        if (app is null) return;
        if (app is AppViewModelBase b) b.OnClosed();
        _windows.Close(app);
    }

    [RelayCommand]
    private void FocusWindow(IAppViewModel? app)
    {
        if (app is null) return;
        _windows.Focus(app);
    }

    [RelayCommand]
    private void ToggleTheme() => IsDarkTheme = !IsDarkTheme;

    private void SyncWindows()
    {
        Windows.Clear();
        foreach (var w in _windows.Windows)
        {
            Windows.Add(w);
        }
    }
}

public sealed record DesktopIcon(string Label, string Emoji, IRelayCommand Command);
