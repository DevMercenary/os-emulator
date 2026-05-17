using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using OsEmulator.Apps.Windows;
using OsEmulator.Core.Apps;
using OsEmulator.Core.Windows;
using Xunit;

namespace OsEmulator.Tests;

public sealed class WindowManagerTests
{
    [Fact]
    public void Open_adds_window_and_fires_event()
    {
        var manager = BuildManager();
        var raised = 0;
        manager.WindowsChanged += () => raised++;

        manager.Open(new FakeApp("Note"));

        manager.Windows.Should().HaveCount(1);
        raised.Should().Be(1);
    }

    [Fact]
    public void Close_removes_window()
    {
        var manager = BuildManager();
        var app = new FakeApp("Note");
        manager.Open(app);

        manager.Close(app);

        manager.Windows.Should().BeEmpty();
    }

    [Fact]
    public void Focus_moves_window_to_front()
    {
        var manager = BuildManager();
        var a = new FakeApp("A");
        var b = new FakeApp("B");
        manager.Open(a);
        manager.Open(b);

        manager.Focus(a);

        manager.Windows[^1].Should().BeSameAs(a);
    }

    private static IWindowManager BuildManager()
    {
        var services = new ServiceCollection().BuildServiceProvider();
        return new WindowManager(services);
    }

    private sealed record FakeApp(string Title) : IAppViewModel
    {
        public string Icon => "?";
    }
}
