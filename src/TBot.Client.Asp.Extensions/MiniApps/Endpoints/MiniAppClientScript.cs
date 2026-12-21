using Microsoft.AspNetCore.Http;
using Microsoft.Net.Http.Headers;

namespace TBot.Client.Asp.Extensions.MiniApps.Endpoints;

internal static class MiniAppClientScript
{
    public const string FileName = "client.js";

    private const string ResourceName = "TBot.MiniApps.client.js";

    private static readonly Lazy<byte[]> Content = new(Load);

    public static async Task HandleAsync(HttpContext context)
    {
        context.Response.ContentType = "text/javascript; charset=utf-8";
        context.Response.Headers[HeaderNames.CacheControl] = "no-cache";
        await context.Response.Body.WriteAsync(Content.Value, context.RequestAborted);
    }

    private static byte[] Load()
    {
        using var stream = typeof(MiniAppClientScript).Assembly.GetManifestResourceStream(ResourceName)
                           ?? throw new InvalidOperationException($"Embedded resource is missing: {ResourceName}");
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }
}
