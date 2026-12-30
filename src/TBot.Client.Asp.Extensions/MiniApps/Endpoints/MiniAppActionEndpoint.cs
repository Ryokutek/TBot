using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TBot.Core.MiniApps;
using TBot.Core.MiniApps.Interfaces;

namespace TBot.Client.Asp.Extensions.MiniApps.Endpoints;

internal static class MiniAppActionEndpoint
{
    public const string ActionParameter = "action";

    public static async Task HandleAsync(HttpContext context)
    {
        var action = (string)context.GetRouteValue(ActionParameter)!;
        var miniAppContext = context.RequestServices.GetRequiredService<MiniAppContext>();
        try {
            var payload = await MiniAppPayloadReader.ReadAsync(context);
            var engine = context.RequestServices.GetRequiredService<IMiniAppEngineService>();
            var result = await engine.ExecuteAsync(action, miniAppContext, payload, context.RequestAborted);
            await MiniAppResponseWriter.WriteAsync(context, result);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested) {
        }
        catch (BadHttpRequestException exception) when (!context.Response.HasStarted) {
            await MiniAppResponseWriter.WriteUnreadableBodyAsync(context, exception);
        }
        catch (Exception exception) when (!context.Response.HasStarted) {
            context.RequestServices.GetService<ILogger<TBotMiniAppRouteBuilder>>()?.LogError(
                exception, "Mini App action failed. Action: {Action}, UserId: {UserId}", action, miniAppContext.UserId);
            await MiniAppResponseWriter.WriteInternalErrorAsync(context, "Action failed");
        }
    }
}
