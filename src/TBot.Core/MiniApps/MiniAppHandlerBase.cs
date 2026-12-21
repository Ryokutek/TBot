using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Results;

namespace TBot.Core.MiniApps;

public abstract class MiniAppHandlerBase : MiniAppHandlerCore
{
    protected sealed override Task<MiniAppResult> HandleAsync(MiniAppPayload payload, CancellationToken cancellationToken)
    {
        return HandleAsync(cancellationToken);
    }

    protected abstract Task<MiniAppResult> HandleAsync(CancellationToken cancellationToken);
}
