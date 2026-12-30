using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Streams;

namespace TBot.Core.MiniApps.Interfaces;

public interface IMiniAppStreamEngineService
{
    Task<MiniAppStreamResult> OpenAsync(
        string stream,
        MiniAppContext context,
        MiniAppPayload payload,
        CancellationToken cancellationToken = default);
}
