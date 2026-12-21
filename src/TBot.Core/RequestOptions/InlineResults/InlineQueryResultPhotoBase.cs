using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace TBot.Core.RequestOptions.InlineResults;

public abstract class InlineQueryResultPhotoBase(string id) : InlineQueryResult(id)
{
    public override string Type => "photo";

    [JsonProperty("title", NullValueHandling = NullValueHandling.Ignore)]
    public string? Title { get; set; }

    [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
    public string? Description { get; set; }

    [JsonProperty("caption", NullValueHandling = NullValueHandling.Ignore)]
    public string? Caption { get; set; }

    [JsonProperty("parse_mode", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(StringEnumConverter))]
    public ParseMode? ParseMode { get; set; }
}
