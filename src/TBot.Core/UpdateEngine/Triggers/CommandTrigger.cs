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
        return Matches(context.UpdateDto.Message?.Text, Command);
    }

    public static bool Matches(string? text, string command)
    {
        if (string.IsNullOrEmpty(text) || text[0] != CommandPrefix) {
            return false;
        }

        var name = text.AsSpan(1);
        var nameEnd = name.IndexOfAny(' ', BotMentionSeparator);
        if (nameEnd >= 0) {
            name = name[..nameEnd];
        }

        return name.Equals(command, StringComparison.OrdinalIgnoreCase);
    }
}
