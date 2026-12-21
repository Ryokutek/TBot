using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;
using TBot.Client.Asp.Extensions.MiniApps.Endpoints;
using TBot.Core.MiniApps;
using TBot.Core.MiniApps.InitData;
using TBot.Core.MiniApps.Interfaces;
using TBot.Core.MiniApps.Results;
using TBot.Core.TBot.EnvironmentManagement;

namespace TBot.Client.Asp.Extensions.MiniApps.Access;

internal static class MiniAppGate
{
    private const string Scheme = "MiniApp ";

    public static RequestDelegate Protect(RequestDelegate next)
    {
        return async context =>
        {
            var services = context.RequestServices;
            var verification = services.GetRequiredService<IMiniAppInitDataVerifier>().Verify(ReadInitData(context.Request));

            if (!verification.IsValid) {
                services.GetService<ILogger<TBotMiniAppRouteBuilder>>()?.LogDebug(
                    "Mini App request rejected. Path: {Path}, Status: {Status}", context.Request.Path, verification.Status);

                context.Response.Headers[HeaderNames.WWWAuthenticate] = Scheme.TrimEnd();
                await MiniAppResponseWriter.WriteAsync(context, Reject(verification.Status));
                return;
            }

            var miniAppContext = new MiniAppContext(verification.InitData);
            services.GetRequiredService<MiniAppContextHolder>().Context = miniAppContext;

            var currentRequest = CurrentRequest.Create(Guid.NewGuid(), miniAppContext.UserId, miniAppContext.UserId);
            using (TBotEnvironment.SetRequest(currentRequest)) {
                await next(context);
            }
        };
    }

    private static string? ReadInitData(HttpRequest request)
    {
        var header = request.Headers.Authorization.ToString();
        return header.StartsWith(Scheme, StringComparison.OrdinalIgnoreCase) ? header[Scheme.Length..].Trim() : null;
    }

    private static MiniAppResult Reject(MiniAppInitDataStatus status)
    {
        return status switch
        {
            MiniAppInitDataStatus.Missing => Unauthorized(MiniAppErrors.InitDataMissing, "Open the app from Telegram"),
            MiniAppInitDataStatus.Malformed => Unauthorized(MiniAppErrors.InitDataMalformed, "Init data cannot be read"),
            MiniAppInitDataStatus.Expired => Unauthorized(MiniAppErrors.InitDataExpired, "Reopen the app to continue"),
            _ => Unauthorized(MiniAppErrors.InitDataInvalid, "Init data signature is invalid")
        };
    }

    private static MiniAppResult Unauthorized(string error, string description)
    {
        return MiniAppResult.Fail(error, description, StatusCodes.Status401Unauthorized);
    }
}
