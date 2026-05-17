using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Styling;
using Microsoft.Extensions.DependencyInjection;
using OsEmulator.Apps;
using OsEmulator.Desktop.Views;
using OsEmulator.ViewModels;

namespace OsEmulator.Desktop;

public partial class App : Application
{
    private IServiceProvider? _services;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    /// <summary>
    /// Composition root. We build the DI container here so every view-model
    /// (Desktop, Notepad, Terminal, FileExplorer) is constructor-injected.
    /// </summary>
    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();
        services.AddOsEmulator();
        services.AddTransient<NotepadViewModel>();
        services.AddTransient<TerminalViewModel>();
        services.AddTransient<FileExplorerViewModel>();
        services.AddSingleton<DesktopViewModel>();
        services.AddSingleton<IServiceProvider>(sp => sp);
        _services = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var vm = _services.GetRequiredService<DesktopViewModel>();
            desktop.MainWindow = new MainWindow
            {
                DataContext = vm,
            };
            vm.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(DesktopViewModel.IsDarkTheme))
                {
                    RequestedThemeVariant = vm.IsDarkTheme ? ThemeVariant.Dark : ThemeVariant.Light;
                }
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
