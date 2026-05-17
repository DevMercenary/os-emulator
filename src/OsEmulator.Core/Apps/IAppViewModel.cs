namespace OsEmulator.Core.Apps;

/// <summary>
/// Marker interface implemented by every "app" view-model that can be opened
/// inside an emulated desktop window. The shell uses <see cref="Title"/> and
/// <see cref="Icon"/> to render the window chrome and taskbar entry.
/// </summary>
public interface IAppViewModel
{
    string Title { get; }
    string Icon { get; }
}
