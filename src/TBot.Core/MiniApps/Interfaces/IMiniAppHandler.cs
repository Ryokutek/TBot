using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Results;

namespace TBot.Core.MiniApps.Interfaces;

public interface IMiniAppHandler
{
    Task<MiniAppResult> ExecuteAsync(MiniAppContext context, MiniAppPayload payload, CancellationToken cancellationToken);
}
