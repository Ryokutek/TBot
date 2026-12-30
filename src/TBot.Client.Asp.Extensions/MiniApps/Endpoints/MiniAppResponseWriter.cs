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

    public static Task WriteUnreadableBodyAsync(HttpContext context, BadHttpRequestException exception)
    {
        var error = exception.StatusCode == StatusCodes.Status413PayloadTooLarge
            ? MiniAppErrors.PayloadTooLarge
            : MiniAppErrors.InvalidPayload;
        return WriteAsync(context, MiniAppResult.Fail(error, "Request body cannot be read", exception.StatusCode));
    }

    public static Task WriteInternalErrorAsync(HttpContext context, string description)
    {
        return WriteAsync(context, MiniAppResult.Fail(MiniAppErrors.Internal, description, StatusCodes.Status500InternalServerError));
    }
}
