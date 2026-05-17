using Microsoft.Extensions.DependencyInjection;
using OsEmulator.Apps.Terminal;
using OsEmulator.Apps.Vfs;
using OsEmulator.Apps.Windows;
using OsEmulator.Core.Terminal;
using OsEmulator.Core.Vfs;
using OsEmulator.Core.Windows;

namespace OsEmulator.Apps;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register all OS Emulator services. The Avalonia host calls this once
    /// from <c>App.OnFrameworkInitializationCompleted</c>.
    /// </summary>
    public static IServiceCollection AddOsEmulator(this IServiceCollection services)
    {
        services.AddSingleton<IVirtualFileSystem, InMemoryVfs>();
        services.AddSingleton<IWindowManager, WindowManager>();

        // Terminal command set.
        services.AddSingleton<ICommandHandler, LsCommand>();
        services.AddSingleton<ICommandHandler, CdCommand>();
        services.AddSingleton<ICommandHandler, CatCommand>();
        services.AddSingleton<ICommandHandler, EchoCommand>();
        services.AddSingleton<ICommandHandler, MkdirCommand>();
        services.AddSingleton<ICommandHandler, RmCommand>();
        services.AddSingleton<ICommandHandler, PwdCommand>();
        services.AddSingleton<ICommandHandler, HelpCommand>();
        services.AddSingleton<CommandRegistry>();

        return services;
    }
}
