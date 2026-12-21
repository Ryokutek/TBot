using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Results;

namespace TBot.Core.MiniApps.Interfaces;

public interface IMiniAppEngineService
{
    Task<MiniAppResult> ExecuteAsync(
        string action,
        MiniAppContext context,
        MiniAppPayload payload,
        CancellationToken cancellationToken = default);
}
