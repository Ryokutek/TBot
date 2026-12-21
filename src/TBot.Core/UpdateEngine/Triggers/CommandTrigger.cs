namespace TBot.Core.UpdateEngine.Triggers;

public class CommandTrigger<THandler> : SyncUpdateTrigger<THandler>
{
    private const char CommandPrefix = '/';
    private const char BotMentionSeparator = '@';

    public CommandTrigger(string command)
    {
        Command = command.TrimStart(CommandPrefix);
    }

    public string Command { get; }

    protected override bool Check(UpdateContext context)
    {
        return Matches(context.UpdateDto.Message?.Text, Command, context.BotUsername);
    }

    public static bool Matches(string? text, string command, string? botUsername = null)
    {
        if (string.IsNullOrEmpty(text) || text[0] != CommandPrefix) {
            return false;
        }

        var token = text.AsSpan(1);
        var tokenEnd = token.IndexOfAny(' ', '\n');
        if (tokenEnd >= 0) {
            token = token[..tokenEnd];
        }

        var name = token;
        var mentionStart = token.IndexOf(BotMentionSeparator);
        if (mentionStart >= 0) {
            name = token[..mentionStart];
            var mention = token[(mentionStart + 1)..];
            if (botUsername is not null && !mention.Equals(botUsername, StringComparison.OrdinalIgnoreCase)) {
                return false;
            }
        }

        return name.Equals(command, StringComparison.OrdinalIgnoreCase);
    }
}
