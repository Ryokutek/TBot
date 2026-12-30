using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Streams;

namespace TBot.Core.MiniApps.Interfaces;

public interface IMiniAppStreamHandler
{
    Task<MiniAppStreamResult> ExecuteAsync(MiniAppContext context, MiniAppPayload payload, CancellationToken cancellationToken);
}
