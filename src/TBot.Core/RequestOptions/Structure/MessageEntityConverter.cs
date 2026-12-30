using Newtonsoft.Json;
using TBot.Dto.Types;
using JsonIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition;
using SystemJson = System.Text.Json.JsonSerializer;
using SystemJsonOptions = System.Text.Json.JsonSerializerOptions;

namespace TBot.Core.RequestOptions.Structure;

public class MessageEntityConverter : JsonConverter
{
    private static readonly SystemJsonOptions SerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public override bool CanRead => false;

    public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
    {
        writer.WriteRawValue(SystemJson.Serialize(value, SerializerOptions));
    }

    public override object ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
    {
        throw new NotSupportedException();
    }

    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(MessageEntityDto);
    }
}
