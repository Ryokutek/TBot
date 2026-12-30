using Newtonsoft.Json;
using TBot.Dto.Types;

namespace TBot.Core.RequestOptions.Reply;

public class ChatIdentifierConverter : JsonConverter<ChatIdentifier>
{
    public override bool CanRead => false;

    public override void WriteJson(JsonWriter writer, ChatIdentifier? value, JsonSerializer serializer)
    {
        writer.WriteValue(value?.ToString());
    }

    public override ChatIdentifier ReadJson(
        JsonReader reader,
        Type objectType,
        ChatIdentifier? existingValue,
        bool hasExistingValue,
        JsonSerializer serializer)
    {
        throw new NotSupportedException();
    }
}
