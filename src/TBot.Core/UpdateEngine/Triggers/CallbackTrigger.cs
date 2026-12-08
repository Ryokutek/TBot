namespace TBot.Core.UpdateEngine.Triggers;

public class CallbackTrigger<THandler>(string route) : SyncUpdateTrigger<THandler>
{
    public const char ArgumentSeparator = ':';

    public string Route { get; } = route;

    protected override bool Check(UpdateContext context)
    {
        return Matches(context.UpdateDto.CallbackQuery?.Data, Route);
    }

    public static bool Matches(string? callbackData, string route)
    {
        if (callbackData is null || !callbackData.StartsWith(route, StringComparison.Ordinal)) {
            return false;
        }

        return callbackData.Length == route.Length || callbackData[route.Length] == ArgumentSeparator;
    }
}
