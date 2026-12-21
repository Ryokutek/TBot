using System.Text.RegularExpressions;

namespace TBot.Core.MiniApps;

public sealed partial class MiniAppRoute
{
    public MiniAppRoute(string action, Type handlerType)
    {
        if (!ActionRegex().IsMatch(action)) {
            throw new ArgumentException(
                $"Mini App action may contain only latin letters, digits, '.', '_' and '-'. Action: '{action}'", nameof(action));
        }

        Action = action;
        HandlerType = handlerType;
    }

    public string Action { get; }
    public Type HandlerType { get; }

    [GeneratedRegex(@"\A[a-zA-Z0-9][a-zA-Z0-9._-]*\z")]
    private static partial Regex ActionRegex();
}
