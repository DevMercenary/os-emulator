using CommunityToolkit.Mvvm.ComponentModel;
using OsEmulator.Core.Apps;

namespace OsEmulator.ViewModels;

/// <summary>
/// Base class for every in-shell "app". <see cref="ObservableObject"/> from
/// CommunityToolkit.Mvvm gives derived view-models <c>[ObservableProperty]</c>
/// and <c>[RelayCommand]</c> source-generation for free.
/// </summary>
public abstract class AppViewModelBase : ObservableObject, IAppViewModel
{
    public abstract string Title { get; }
    public abstract string Icon { get; }

    /// <summary>
    /// Lifecycle hook the shell invokes when this app's window is closed.
    /// Override to release resources or persist state.
    /// </summary>
    public virtual void OnClosed() { }
}
