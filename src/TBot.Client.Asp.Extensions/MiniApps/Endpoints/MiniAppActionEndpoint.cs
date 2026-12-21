using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TBot.Core.MiniApps;
using TBot.Core.MiniApps.Interfaces;
using TBot.Core.MiniApps.Payloads;
using TBot.Core.MiniApps.Results;
using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace TBot.Client.Asp.Extensions.MiniApps.Endpoints;

internal static class MiniAppActionEndpoint
{
    public const string ActionParameter = "action";

    public static async Task HandleAsync(HttpContext context)
    {
        var action = (string)context.GetRouteValue(ActionParameter)!;
        var miniAppContext = context.RequestServices.GetRequiredService<MiniAppContext>();
        try {
            var payload = await ReadPayloadAsync(context);
            var engine = context.RequestServices.GetRequiredService<IMiniAppEngineService>();
            var result = await engine.ExecuteAsync(action, miniAppContext, payload, context.RequestAborted);
            await MiniAppResponseWriter.WriteAsync(context, result);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested) {
        }
        catch (BadHttpRequestException exception) when (!context.Response.HasStarted) {
            var error = exception.StatusCode == StatusCodes.Status413PayloadTooLarge
                ? MiniAppErrors.PayloadTooLarge
                : MiniAppErrors.InvalidPayload;
            await MiniAppResponseWriter.WriteAsync(context, MiniAppResult.Fail(error, "Request body cannot be read", exception.StatusCode));
        }
        catch (Exception exception) when (!context.Response.HasStarted) {
            context.RequestServices.GetService<ILogger<TBotMiniAppRouteBuilder>>()?.LogError(
                exception, "Mini App action failed. Action: {Action}, UserId: {UserId}", action, miniAppContext.UserId);
            await MiniAppResponseWriter.WriteAsync(
                context,
                MiniAppResult.Fail(MiniAppErrors.Internal, "Action failed", StatusCodes.Status500InternalServerError));
        }
    }

    private static async Task<MiniAppPayload> ReadPayloadAsync(HttpContext context)
    {
        var serializerOptions = context.RequestServices.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;
        using var buffer = new MemoryStream();
        await context.Request.Body.CopyToAsync(buffer, context.RequestAborted);
        return new MiniAppPayload(buffer.ToArray(), serializerOptions);
    }
}
