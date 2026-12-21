using Newtonsoft.Json;
using TBot.Core.RequestOptions.InlineResults.Contents;

namespace TBot.Core.RequestOptions.InlineResults;

public class InlineQueryResultArticle(string id, string title, InputTextMessageContent content) : InlineQueryResult(id)
{
    public override string Type => "article";

    [JsonProperty("title")]
    public string Title { get; set; } = title;

    [JsonProperty("input_message_content")]
    public InputTextMessageContent InputMessageContent { get; set; } = content;

    [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
    public string? Description { get; set; }

    [JsonProperty("thumbnail_url", NullValueHandling = NullValueHandling.Ignore)]
    public string? ThumbnailUrl { get; set; }
}
