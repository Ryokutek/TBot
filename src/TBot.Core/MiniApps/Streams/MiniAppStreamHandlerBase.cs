using TBot.Core.MiniApps.Payloads;

namespace TBot.Core.MiniApps.Streams;

public abstract class MiniAppStreamHandlerBase : MiniAppStreamHandlerCore
{
    protected sealed override Task<MiniAppStreamResult> HandleAsync(MiniAppPayload payload, CancellationToken cancellationToken)
    {
        return HandleAsync(cancellationToken);
    }

    protected abstract Task<MiniAppStreamResult> HandleAsync(CancellationToken cancellationToken);
}
