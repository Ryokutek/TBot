namespace TBot.Core.MiniApps.Payloads;

public sealed class MiniAppPayloadException(string message, Exception? innerException = null)
    : Exception(message, innerException);
