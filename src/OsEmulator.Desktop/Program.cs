using Avalonia;
using Avalonia.ReactiveUI;

namespace OsEmulator.Desktop;

internal static class Program
{
    /// <summary>Avalonia configuration entry point.</summary>
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI();

    [STAThread]
    public static int Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
}
