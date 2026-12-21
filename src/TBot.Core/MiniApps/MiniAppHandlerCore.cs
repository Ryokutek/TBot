using TBot.Core.MiniApps.InitData;
using TBot.Core.MiniApps.Interfaces;
using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Results;
using TBot.Dto.MiniApps;

namespace TBot.Core.MiniApps;

public abstract class MiniAppHandlerCore : IMiniAppHandler
{
    protected MiniAppInitData InitData { get; private set; } = null!;
    protected MiniAppUserDto User { get; private set; } = null!;
    protected long UserId { get; private set; }
    protected string? StartParam { get; private set; }

    public Task<MiniAppResult> ExecuteAsync(MiniAppContext context, MiniAppPayload payload, CancellationToken cancellationToken)
    {
        InitData = context.InitData;
        User = context.User;
        UserId = context.UserId;
        StartParam = context.StartParam;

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
