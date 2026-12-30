namespace TBot.Core.MiniApps.Streams;

public sealed class MiniAppStreamEvent
{
    public MiniAppStreamEvent(string name, object? data = null)
    {
        if (string.IsNullOrWhiteSpace(name) || name.AsSpan().IndexOfAny('\r', '\n') >= 0) {
            throw new ArgumentException("Stream event name must be a single non-empty line", nameof(name));
        }

        Name = name;
        Data = data;
    }

    public string Name { get; }
    public object? Data { get; }
}
