namespace TBot.Core.MiniApps;

public sealed class MiniAppRoute
{
    public MiniAppRoute(string action, Type handlerType)
    {
        if (!MiniAppRouteName.IsValid(action)) {
            throw new ArgumentException(
                $"Mini App action may contain only latin letters, digits, '.', '_' and '-'. Action: '{action}'", nameof(action));
        }

        Action = action;
        HandlerType = handlerType;
    }

    public string Action { get; }
    public Type HandlerType { get; }
}
