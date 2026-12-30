using TBot.Core.MiniApps.Interfaces;
using TBot.Core.MiniApps.Payloads;

namespace TBot.Core.MiniApps.Streams;

public abstract class MiniAppStreamHandlerCore : MiniAppContextHandler, IMiniAppStreamHandler
{
    public Task<MiniAppStreamResult> ExecuteAsync(MiniAppContext context, MiniAppPayload payload, CancellationToken cancellationToken)
    {
        SetContext(context);
        return HandleAsync(payload, cancellationToken);
    }

    protected abstract Task<MiniAppStreamResult> HandleAsync(MiniAppPayload payload, CancellationToken cancellationToken);

    protected static MiniAppStreamResult Open(IAsyncEnumerable<MiniAppStreamEvent> events)
    {
        return MiniAppStreamResult.Open(events);
    }

    protected static MiniAppStreamResult Fail(string error, string? description = null, int statusCode = 400)
    {
        return MiniAppStreamResult.Fail(error, description, statusCode);
    }
}
