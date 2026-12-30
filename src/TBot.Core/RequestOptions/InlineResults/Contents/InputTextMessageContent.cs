using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace TBot.Core.RequestOptions.InlineResults.Contents;

public class InputTextMessageContent(string messageText)
{
    [JsonProperty("message_text")]
    public string MessageText { get; set; } = messageText;

    [JsonProperty("parse_mode", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(StringEnumConverter))]
    public ParseMode? ParseMode { get; set; }

    [JsonProperty("link_preview_options", NullValueHandling = NullValueHandling.Ignore)]
    public LinkPreviewOptions? LinkPreviewOptions { get; set; }
}
