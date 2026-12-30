using TBot.Core.MiniApps.Payloads;

namespace TBot.Core.MiniApps.Streams;

public abstract class MiniAppStreamHandlerBase<TRequest> : MiniAppStreamHandlerCore
{
    protected sealed override Task<MiniAppStreamResult> HandleAsync(MiniAppPayload payload, CancellationToken cancellationToken)
    {
        return HandleAsync(payload.Read<TRequest>(), cancellationToken);
    }

    protected abstract Task<MiniAppStreamResult> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
