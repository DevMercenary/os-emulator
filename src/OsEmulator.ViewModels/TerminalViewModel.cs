using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OsEmulator.Apps.Terminal;
using OsEmulator.Core.Terminal;
using OsEmulator.Core.Vfs;

namespace OsEmulator.ViewModels;

/// <summary>
/// A tiny shell that dispatches commands through <see cref="CommandRegistry"/>.
/// Maintains a session-scoped <see cref="TerminalContext"/> (cwd) and an
/// observable transcript that the view binds to.
/// </summary>
public sealed partial class TerminalViewModel : AppViewModelBase
{
    private readonly CommandRegistry _registry;
    private readonly TerminalContext _context;

    public ObservableCollection<TerminalLine> Transcript { get; } = [];

    [ObservableProperty]
    private string _input = string.Empty;

    public override string Title => $"Terminal — {_context.Cwd}";
    public override string Icon => "🖥";

    public TerminalViewModel(IVirtualFileSystem vfs, CommandRegistry registry)
    {
        _registry = registry;
        _context = new TerminalContext(vfs);
        Transcript.Add(new TerminalLine("OS Emulator — type 'help' for commands.", IsCommand: false));
    }

    [RelayCommand]
    public async Task Submit()
    {
        var line = Input.Trim();
        Input = string.Empty;
        Transcript.Add(new TerminalLine($"{_context.Cwd}$ {line}", IsCommand: true));
        if (line.Length == 0) return;

        var result = await _registry.RunAsync(_context, line, CancellationToken.None);
        if (!string.IsNullOrEmpty(result))
        {
            Transcript.Add(new TerminalLine(result, IsCommand: false));
        }
        OnPropertyChanged(nameof(Title));
    }
}

public sealed record TerminalLine(string Text, bool IsCommand);
