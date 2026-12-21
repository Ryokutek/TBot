using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Results;

namespace TBot.Core.MiniApps;

public abstract class MiniAppHandlerBase<TRequest> : MiniAppHandlerCore
{
    protected sealed override Task<MiniAppResult> HandleAsync(MiniAppPayload payload, CancellationToken cancellationToken)
    {
        return HandleAsync(payload.Read<TRequest>(), cancellationToken);
    }

    protected abstract Task<MiniAppResult> HandleAsync(TRequest request, CancellationToken cancellationToken);
}
