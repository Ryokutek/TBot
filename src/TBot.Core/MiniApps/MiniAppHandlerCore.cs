using TBot.Core.MiniApps.Interfaces;
using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Results;

namespace TBot.Core.MiniApps;

public abstract class MiniAppHandlerCore : MiniAppContextHandler, IMiniAppHandler
{
    public Task<MiniAppResult> ExecuteAsync(MiniAppContext context, MiniAppPayload payload, CancellationToken cancellationToken)
    {
        SetContext(context);
        return HandleAsync(payload, cancellationToken);
    }

    protected abstract Task<MiniAppResult> HandleAsync(MiniAppPayload payload, CancellationToken cancellationToken);

    protected static MiniAppResult Ok(object? value = null)
    {
        return MiniAppResult.Ok(value);
    }

    protected static MiniAppResult Fail(string error, string? description = null, int statusCode = 400)
    {
        return MiniAppResult.Fail(error, description, statusCode);
    }
}
