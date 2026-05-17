using Microsoft.Extensions.DependencyInjection;
using OsEmulator.Core.Apps;
using OsEmulator.Core.Windows;

namespace OsEmulator.Apps.Windows;

public sealed class WindowManager(IServiceProvider services) : IWindowManager
{
    private readonly List<IAppViewModel> _windows = [];

    public IReadOnlyList<IAppViewModel> Windows => _windows;

    public event Action? WindowsChanged;

    public void Open<TApp>() where TApp : class, IAppViewModel =>
        Open(services.GetRequiredService<TApp>());

    public void Open(IAppViewModel app)
    {
        ArgumentNullException.ThrowIfNull(app);
        _windows.Add(app);
        WindowsChanged?.Invoke();
    }

    public void Close(IAppViewModel app)
    {
        ArgumentNullException.ThrowIfNull(app);
        if (_windows.Remove(app))
        {
            WindowsChanged?.Invoke();
        }
    }

    public void Focus(IAppViewModel app)
    {
        ArgumentNullException.ThrowIfNull(app);
        if (_windows.Remove(app))
        {
            _windows.Add(app);
            WindowsChanged?.Invoke();
        }
    }
}
