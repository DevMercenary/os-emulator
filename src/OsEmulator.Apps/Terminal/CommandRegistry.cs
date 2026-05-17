using OsEmulator.Core.Terminal;

namespace OsEmulator.Apps.Terminal;

/// <summary>
/// In-memory dispatch table built once from the DI-resolved
/// <see cref="ICommandHandler"/> set. The terminal VM looks commands up here.
/// </summary>
public sealed class CommandRegistry
{
    private readonly Dictionary<string, ICommandHandler> _handlers;

    public CommandRegistry(IEnumerable<ICommandHandler> handlers)
    {
        ArgumentNullException.ThrowIfNull(handlers);
        _handlers = handlers.ToDictionary(h => h.Name, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<ICommandHandler> All => _handlers.Values;

    public ICommandHandler? Find(string name) =>
        _handlers.TryGetValue(name, out var handler) ? handler : null;

    public async Task<string> RunAsync(TerminalContext context, string line, CancellationToken ct)
    {
        var trimmed = line.Trim();
        if (trimmed.Length == 0) return string.Empty;

        var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var name = parts[0];
        var args = parts.Length > 1 ? parts[1..] : [];

        var handler = Find(name);
        if (handler is null)
        {
            return $"unknown command: {name}";
        }
        return await handler.ExecuteAsync(context, args, ct);
    }
}
