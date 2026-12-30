using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TBot.Core.MiniApps;
using TBot.Core.MiniApps.Interfaces;
using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Results;
using TBot.Core.MiniApps.Streams;

namespace TBot.Client.Services.MiniApps;

public sealed class MiniAppStreamEngineService(
    IServiceProvider serviceProvider,
    IEnumerable<MiniAppStreamRoute> routes,
    ILogger<MiniAppStreamEngineService>? logger = null) : IMiniAppStreamEngineService
{
    public async Task<MiniAppStreamResult> OpenAsync(
        string stream,
        MiniAppContext context,
        MiniAppPayload payload,
        CancellationToken cancellationToken = default)
    {
        var route = routes.FirstOrDefault(route => string.Equals(route.Stream, stream, StringComparison.Ordinal));
        if (route is null) {
            return MiniAppStreamResult.Fail(MiniAppErrors.UnknownStream, "Stream is not registered", 404);
        }

        var handler = (IMiniAppStreamHandler)ActivatorUtilities
            .GetServiceOrCreateInstance(serviceProvider, route.HandlerType);

        try {
            return await handler.ExecuteAsync(context, payload, cancellationToken);
        }
        catch (MiniAppPayloadException exception) {
            logger?.LogDebug(exception, "Mini App payload rejected. Stream: {Stream}, UserId: {UserId}", route.Stream, context.UserId);
            return MiniAppStreamResult.Fail(MiniAppErrors.InvalidPayload, exception.Message);
        }
    }
}
