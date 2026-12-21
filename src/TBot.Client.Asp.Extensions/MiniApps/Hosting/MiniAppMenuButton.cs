namespace TBot.Client.Asp.Extensions.MiniApps.Hosting;

internal sealed class MiniAppMenuButton(string text, string? path)
{
    public string Text { get; } = text;
    public string? Path { get; } = path;
}
