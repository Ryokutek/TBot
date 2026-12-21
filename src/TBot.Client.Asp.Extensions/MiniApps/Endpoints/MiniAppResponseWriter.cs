using Microsoft.AspNetCore.Http;
using TBot.Core.MiniApps.Results;

namespace TBot.Client.Asp.Extensions.MiniApps.Endpoints;

internal static class MiniAppResponseWriter
{
    public static Task WriteAsync(HttpContext context, MiniAppResult result)
    {
        context.Response.StatusCode = result.StatusCode;
        return context.Response.WriteAsJsonAsync(
            new MiniAppResponse
            {
                Ok = result.IsOk,
                Result = result.Value,
                Error = result.Error,
                Description = result.Description
            },
            context.RequestAborted);
    }
}
