using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TBot.Core.MiniApps;
using TBot.Core.MiniApps.Interfaces;
using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Results;

namespace TBot.Client.Services.MiniApps;

public sealed class MiniAppEngineService(
    IServiceProvider serviceProvider,
    IEnumerable<MiniAppRoute> routes,
    ILogger<MiniAppEngineService>? logger = null) : IMiniAppEngineService
{
    public async Task<MiniAppResult> ExecuteAsync(
        string action,
        MiniAppContext context,
        MiniAppPayload payload,
        CancellationToken cancellationToken = default)
    {
        var route = routes.FirstOrDefault(route => string.Equals(route.Action, action, StringComparison.Ordinal));
        if (route is null) {
            return MiniAppResult.Fail(MiniAppErrors.UnknownAction, "Action is not registered", 404);
        }

        var handler = (IMiniAppHandler)ActivatorUtilities
            .GetServiceOrCreateInstance(serviceProvider, route.HandlerType);

        try {
            return await handler.ExecuteAsync(context, payload, cancellationToken);
        }
        catch (MiniAppPayloadException exception) {
            logger?.LogDebug(exception, "Mini App payload rejected. Action: {Action}, UserId: {UserId}", route.Action, context.UserId);
            return MiniAppResult.Fail(MiniAppErrors.InvalidPayload, exception.Message);
        }
    }
}
