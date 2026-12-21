using System.Text.Json;

namespace TBot.Core.MiniApps.Payloads;

public sealed class MiniAppPayload(ReadOnlyMemory<byte> body, JsonSerializerOptions serializerOptions)
{
    public bool IsEmpty => body.IsEmpty;

    public TRequest Read<TRequest>()
    {
        if (IsEmpty) {
            throw new MiniAppPayloadException("Request body is empty");
        }

        try {
            return JsonSerializer.Deserialize<TRequest>(body.Span, serializerOptions)
                   ?? throw new MiniAppPayloadException("Request body is null");
        }
        catch (JsonException exception) {
            throw new MiniAppPayloadException("Request body does not match the action", exception);
        }
    }
}
