namespace TBot.Core.MiniApps.Streams;

public sealed class MiniAppStreamRoute
{
    public MiniAppStreamRoute(string stream, Type handlerType)
    {
        if (!MiniAppRouteName.IsValid(stream)) {
            throw new ArgumentException(
                $"Mini App stream may contain only latin letters, digits, '.', '_' and '-'. Stream: '{stream}'", nameof(stream));
        }

        Stream = stream;
        HandlerType = handlerType;
    }

    public string Stream { get; }
    public Type HandlerType { get; }
}
