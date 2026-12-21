namespace TBot.Core.UpdateEngine;

public sealed class BotIdentity
{
    private const char MentionPrefix = '@';

    private volatile string? _username;

    public string? Username => _username;

    public void SetUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username)) {
            throw new ArgumentException("Bot username cannot be empty", nameof(username));
        }

        _username = username.TrimStart(MentionPrefix);
    }
}
