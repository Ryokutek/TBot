using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TBot.Core.MiniApps.Payloads;
using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace TBot.Client.Asp.Extensions.MiniApps.Endpoints;

internal static class MiniAppPayloadReader
{
    public static async Task<MiniAppPayload> ReadAsync(HttpContext context)
    {
        var serializerOptions = context.RequestServices.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;
        using var buffer = new MemoryStream();
        await context.Request.Body.CopyToAsync(buffer, context.RequestAborted);
        return new MiniAppPayload(buffer.ToArray(), serializerOptions);
    }
}
