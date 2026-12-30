using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TBot.Core.MiniApps;
using TBot.Core.MiniApps.Interfaces;

namespace TBot.Client.Asp.Extensions.MiniApps.Endpoints;

internal static class MiniAppStreamEndpoint
{
    public const string PathPrefix = "stream";
    public const string StreamParameter = "stream";

    public static async Task HandleAsync(HttpContext context)
    {
        var stream = (string)context.GetRouteValue(StreamParameter)!;
        var services = context.RequestServices;
        var miniAppContext = services.GetRequiredService<MiniAppContext>();
        var lifetime = services.GetRequiredService<IHostApplicationLifetime>();
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted, lifetime.ApplicationStopping);
        try {
            var payload = await MiniAppPayloadReader.ReadAsync(context);
            var engine = services.GetRequiredService<IMiniAppStreamEngineService>();
            var result = await engine.OpenAsync(stream, miniAppContext, payload, cancellation.Token);
            if (!result.IsOpen) {
                await MiniAppResponseWriter.WriteAsync(context, result.Refusal);
                return;
            }

            await MiniAppStreamWriter.WriteAsync(context, result.Events, cancellation);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) {
            context.Abort();
        }
        catch (BadHttpRequestException exception) when (!context.Response.HasStarted) {
            await MiniAppResponseWriter.WriteUnreadableBodyAsync(context, exception);
        }
        catch (Exception exception) {
            services.GetService<ILogger<TBotMiniAppRouteBuilder>>()?.LogError(
                exception, "Mini App stream failed. Stream: {Stream}, UserId: {UserId}", stream, miniAppContext.UserId);
            await EndFailedAsync(context);
        }
    }

    private static Task EndFailedAsync(HttpContext context)
    {
        if (context.Response.HasStarted) {
            context.Abort();
            return Task.CompletedTask;
        }

        return MiniAppResponseWriter.WriteInternalErrorAsync(context, "Stream failed");
    }
}
