using OsEmulator.Core.Apps;

namespace OsEmulator.Core.Windows;

/// <summary>
/// The shell-side service that owns the list of open windows and decides
/// when one is created or closed. View-models call <see cref="Open{TApp}"/>
/// and never need a reference to a concrete window implementation.
/// </summary>
public interface IWindowManager
{
    /// <summary>Open a new window hosting an <typeparamref name="TApp"/>.</summary>
    void Open<TApp>() where TApp : class, IAppViewModel;

    /// <summary>Open a new window hosting a specific instance.</summary>
    void Open(IAppViewModel app);

    /// <summary>Close a window previously returned in <see cref="Windows"/>.</summary>
    void Close(IAppViewModel app);

    /// <summary>Bring a window to the front.</summary>
    void Focus(IAppViewModel app);

    /// <summary>Currently-open windows, in z-order (back-to-front).</summary>
    IReadOnlyList<IAppViewModel> Windows { get; }

    event Action? WindowsChanged;
}
