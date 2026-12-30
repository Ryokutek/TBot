namespace TBot.Core.UpdateEngine.Triggers;

public class ChosenInlineResultTrigger<THandler>(string route) : SyncUpdateTrigger<THandler>
{
    public string Route { get; } = route;

    protected override bool Check(UpdateContext context)
    {
        return CallbackTrigger<THandler>.Matches(context.UpdateDto.ChosenInlineResult?.ResultId, Route);
    }
}
