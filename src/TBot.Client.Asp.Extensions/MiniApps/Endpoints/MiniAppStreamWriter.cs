using System.Buffers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using TBot.Core.ConfigureOptions;
using TBot.Core.MiniApps.Streams;
using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace TBot.Client.Asp.Extensions.MiniApps.Endpoints;

internal static class MiniAppStreamWriter
{
    private static readonly byte[] Heartbeat = ": heartbeat\n\n"u8.ToArray();

    public static async Task WriteAsync(
        HttpContext context,
        IAsyncEnumerable<MiniAppStreamEvent> events,
        CancellationTokenSource cancellation)
    {
        var services = context.RequestServices;
        var serializerOptions = services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;
        var heartbeatInterval = services.GetRequiredService<IOptions<MiniAppOptions>>().Value.StreamHeartbeat;
        var response = context.Response;

        await StartAsync(context, cancellation.Token);

        using var heartbeatTimer = new PeriodicTimer(heartbeatInterval, services.GetRequiredService<TimeProvider>());
        await using var enumerator = events.GetAsyncEnumerator(cancellation.Token);
        var next = enumerator.MoveNextAsync().AsTask();
        try {
            var heartbeat = heartbeatTimer.WaitForNextTickAsync(cancellation.Token).AsTask();
            while (true) {
                await Task.WhenAny(next, heartbeat);
                if (!next.IsCompleted && !cancellation.IsCancellationRequested) {
                    await SendAsync(response, Heartbeat, cancellation.Token);
                    heartbeat = heartbeatTimer.WaitForNextTickAsync(cancellation.Token).AsTask();
                    continue;
                }

                var hasEvent = await next;
                cancellation.Token.ThrowIfCancellationRequested();
                if (!hasEvent) {
                    return;
                }

                await SendAsync(response, Format(enumerator.Current, serializerOptions), cancellation.Token);
                next = enumerator.MoveNextAsync().AsTask();
            }
        }
        finally {
            await FinishAsync(next, cancellation);
        }
    }

    private static Task StartAsync(HttpContext context, CancellationToken cancellationToken)
    {
        context.Features.Get<IHttpResponseBodyFeature>()?.DisableBuffering();

        var headers = context.Response.Headers;
        headers.ContentType = "text/event-stream";
        headers.CacheControl = "no-store";
        headers.ContentEncoding = "identity";
        headers["X-Accel-Buffering"] = "no";
        return context.Response.Body.FlushAsync(cancellationToken);
    }

    private static async Task SendAsync(HttpResponse response, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        await response.Body.WriteAsync(content, cancellationToken);
        await response.Body.FlushAsync(cancellationToken);
    }

    private static ReadOnlyMemory<byte> Format(MiniAppStreamEvent streamEvent, JsonSerializerOptions serializerOptions)
    {
        var buffer = new ArrayBufferWriter<byte>();
        Encoding.UTF8.GetBytes($"event: {streamEvent.Name}\ndata: ", buffer);

        var writerOptions = new JsonWriterOptions { Encoder = serializerOptions.Encoder, MaxDepth = serializerOptions.MaxDepth };
        using (var writer = new Utf8JsonWriter(buffer, writerOptions)) {
            JsonSerializer.Serialize(writer, streamEvent.Data, serializerOptions);
        }

        buffer.Write("\n\n"u8);
        return buffer.WrittenMemory;
    }

    private static async Task FinishAsync(Task next, CancellationTokenSource cancellation)
    {
        if (next.IsCompleted) {
            return;
        }

        await cancellation.CancelAsync();
        await next.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
    }
}
