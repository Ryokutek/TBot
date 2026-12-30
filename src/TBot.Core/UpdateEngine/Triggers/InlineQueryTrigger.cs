namespace TBot.Core.UpdateEngine.Triggers;

public class InlineQueryTrigger<THandler> : SyncUpdateTrigger<THandler>
{
    protected override bool Check(UpdateContext context)
    {
        return context.UpdateDto.InlineQuery is not null;
    }
}
