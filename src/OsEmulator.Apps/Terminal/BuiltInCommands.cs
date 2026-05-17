using OsEmulator.Core.Terminal;
using OsEmulator.Core.Vfs;

namespace OsEmulator.Apps.Terminal;

public sealed class LsCommand : ICommandHandler
{
    public string Name => "ls";
    public string Description => "List directory contents.";

    public Task<string> ExecuteAsync(TerminalContext context, IReadOnlyList<string> args, CancellationToken ct)
    {
        var target = args.Count > 0 ? context.Resolve(args[0]) : context.Cwd;
        var node = context.Vfs.Get(target);
        if (node is null) return Task.FromResult($"ls: {target}: no such file or directory");
        if (!node.IsDirectory) return Task.FromResult(node.Name);

        var entries = node.Children.Values
            .OrderBy(n => !n.IsDirectory)
            .ThenBy(n => n.Name, StringComparer.Ordinal)
            .Select(n => n.IsDirectory ? $"{n.Name}/" : n.Name);
        return Task.FromResult(string.Join("  ", entries));
    }
}

public sealed class CdCommand : ICommandHandler
{
    public string Name => "cd";
    public string Description => "Change the current directory.";

    public Task<string> ExecuteAsync(TerminalContext context, IReadOnlyList<string> args, CancellationToken ct)
    {
        if (args.Count == 0)
        {
            context.Cwd = "/";
            return Task.FromResult(string.Empty);
        }

        var target = context.Resolve(args[0]);
        var node = context.Vfs.Get(target);
        if (node is null || !node.IsDirectory)
        {
            return Task.FromResult($"cd: {args[0]}: not a directory");
        }
        context.Cwd = target;
        return Task.FromResult(string.Empty);
    }
}

public sealed class CatCommand : ICommandHandler
{
    public string Name => "cat";
    public string Description => "Print a file's contents.";

    public Task<string> ExecuteAsync(TerminalContext context, IReadOnlyList<string> args, CancellationToken ct)
    {
        if (args.Count == 0) return Task.FromResult("cat: missing operand");
        var target = context.Resolve(args[0]);
        var content = context.Vfs.ReadFile(target);
        return Task.FromResult(content ?? $"cat: {args[0]}: no such file");
    }
}

public sealed class EchoCommand : ICommandHandler
{
    public string Name => "echo";
    public string Description => "Echo arguments back to stdout.";

    public Task<string> ExecuteAsync(TerminalContext context, IReadOnlyList<string> args, CancellationToken ct) =>
        Task.FromResult(string.Join(' ', args));
}

public sealed class MkdirCommand : ICommandHandler
{
    public string Name => "mkdir";
    public string Description => "Create a directory.";

    public Task<string> ExecuteAsync(TerminalContext context, IReadOnlyList<string> args, CancellationToken ct)
    {
        if (args.Count == 0) return Task.FromResult("mkdir: missing operand");
        var path = context.Resolve(args[0]);
        context.Vfs.CreateDirectory(path);
        return Task.FromResult(string.Empty);
    }
}

public sealed class RmCommand : ICommandHandler
{
    public string Name => "rm";
    public string Description => "Delete a file or empty directory.";

    public Task<string> ExecuteAsync(TerminalContext context, IReadOnlyList<string> args, CancellationToken ct)
    {
        if (args.Count == 0) return Task.FromResult("rm: missing operand");
        var path = context.Resolve(args[0]);
        return Task.FromResult(context.Vfs.Delete(path) ? string.Empty : $"rm: {args[0]}: no such file");
    }
}

public sealed class PwdCommand : ICommandHandler
{
    public string Name => "pwd";
    public string Description => "Print the working directory.";

    public Task<string> ExecuteAsync(TerminalContext context, IReadOnlyList<string> args, CancellationToken ct) =>
        Task.FromResult(context.Cwd);
}

public sealed class HelpCommand(IServiceProvider services) : ICommandHandler
{
    public string Name => "help";
    public string Description => "Show available commands.";

    public Task<string> ExecuteAsync(TerminalContext context, IReadOnlyList<string> args, CancellationToken ct)
    {
        // CommandRegistry depends on every ICommandHandler — including this one,
        // so it cannot be constructor-injected here. Resolving on Execute breaks
        // the cycle without a deeper Lazy<T> registration.
        var registry = (CommandRegistry)services.GetService(typeof(CommandRegistry))!;
        var lines = registry.All
            .OrderBy(h => h.Name, StringComparer.Ordinal)
            .Select(h => $"{h.Name,-8} — {h.Description}");
        return Task.FromResult(string.Join('\n', lines));
    }
}
