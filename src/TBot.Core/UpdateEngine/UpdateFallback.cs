namespace TBot.Core.UpdateEngine;

public sealed class UpdateFallback(Type handlerType)
{
    public Type HandlerType { get; } = handlerType;
}
