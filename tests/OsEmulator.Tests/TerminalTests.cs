using FluentAssertions;
using OsEmulator.Apps.Terminal;
using OsEmulator.Apps.Vfs;
using OsEmulator.Core.Terminal;
using Xunit;

namespace OsEmulator.Tests;

public sealed class TerminalTests
{
    private static (CommandRegistry reg, TerminalContext ctx, InMemoryVfs vfs) Setup()
    {
        var vfs = new InMemoryVfs();
        var registry = new CommandRegistry([
            new LsCommand(), new CdCommand(), new CatCommand(), new EchoCommand(),
            new MkdirCommand(), new RmCommand(), new PwdCommand(),
        ]);
        return (registry, new TerminalContext(vfs), vfs);
    }

    [Fact]
    public async Task Ls_root_lists_seeded_dirs()
    {
        var (reg, ctx, _) = Setup();
        var output = await reg.RunAsync(ctx, "ls", default);
        output.Should().Contain("docs/").And.Contain("scripts/");
    }

    [Fact]
    public async Task Cd_and_pwd_track_current_directory()
    {
        var (reg, ctx, _) = Setup();
        await reg.RunAsync(ctx, "cd /docs", default);
        var pwd = await reg.RunAsync(ctx, "pwd", default);
        pwd.Should().Be("/docs");
    }

    [Fact]
    public async Task Cd_to_parent_works()
    {
        var (reg, ctx, _) = Setup();
        await reg.RunAsync(ctx, "cd /docs", default);
        await reg.RunAsync(ctx, "cd ..", default);
        var pwd = await reg.RunAsync(ctx, "pwd", default);
        pwd.Should().Be("/");
    }

    [Fact]
    public async Task Echo_concatenates_arguments()
    {
        var (reg, ctx, _) = Setup();
        var output = await reg.RunAsync(ctx, "echo hello world", default);
        output.Should().Be("hello world");
    }

    [Fact]
    public async Task Mkdir_creates_directory()
    {
        var (reg, ctx, vfs) = Setup();
        await reg.RunAsync(ctx, "mkdir /new", default);
        vfs.Exists("/new").Should().BeTrue();
    }

    [Fact]
    public async Task Cat_reads_seeded_welcome_file()
    {
        var (reg, ctx, _) = Setup();
        var output = await reg.RunAsync(ctx, "cat /docs/welcome.txt", default);
        output.Should().Contain("Welcome to OS Emulator");
    }

    [Fact]
    public async Task Unknown_command_reports_error()
    {
        var (reg, ctx, _) = Setup();
        var output = await reg.RunAsync(ctx, "frob", default);
        output.Should().Contain("unknown command");
    }

    [Fact]
    public async Task Rm_removes_file()
    {
        var (reg, ctx, vfs) = Setup();
        vfs.WriteFile("/temp.txt", "x");
        await reg.RunAsync(ctx, "rm /temp.txt", default);
        vfs.Exists("/temp.txt").Should().BeFalse();
    }
}
