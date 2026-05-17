using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using OsEmulator.Apps;
using OsEmulator.Apps.Terminal;
using OsEmulator.Core.Terminal;
using OsEmulator.ViewModels;
using Xunit;

namespace OsEmulator.Tests;

/// <summary>
/// These tests build the same DI container as the Avalonia host so that any
/// circular dependency or missing registration fails CI instead of crashing
/// the UI on launch.
/// </summary>
public sealed class DiCompositionTests
{
    [Fact]
    public void Full_container_resolves_every_view_model()
    {
        using var provider = BuildContainer();

        provider.GetRequiredService<DesktopViewModel>().Should().NotBeNull();
        provider.GetRequiredService<NotepadViewModel>().Should().NotBeNull();
        provider.GetRequiredService<TerminalViewModel>().Should().NotBeNull();
        provider.GetRequiredService<FileExplorerViewModel>().Should().NotBeNull();
    }

    [Fact]
    public async Task Help_command_lists_every_registered_command_through_DI()
    {
        using var provider = BuildContainer();
        var registry = provider.GetRequiredService<CommandRegistry>();
        var help = registry.Find("help");
        help.Should().NotBeNull();

        var vfs = provider.GetRequiredService<Core.Vfs.IVirtualFileSystem>();
        var output = await help!.ExecuteAsync(new TerminalContext(vfs), [], default);

        output.Should().Contain("ls");
        output.Should().Contain("cd");
        output.Should().Contain("help");
    }

    private static ServiceProvider BuildContainer()
    {
        var services = new ServiceCollection();
        services.AddOsEmulator();
        services.AddTransient<NotepadViewModel>();
        services.AddTransient<TerminalViewModel>();
        services.AddTransient<FileExplorerViewModel>();
        services.AddSingleton<DesktopViewModel>();
        return services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });
    }
}
