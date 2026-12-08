namespace TBot.Core.UpdateEngine.Triggers;

public class TextTrigger<THandler>(string text) : SyncUpdateTrigger<THandler>
{
    public string Text { get; } = text;

    protected override bool Check(UpdateContext context)
    {
        return string.Equals(context.UpdateDto.Message?.Text, Text, StringComparison.Ordinal);
    }
}
