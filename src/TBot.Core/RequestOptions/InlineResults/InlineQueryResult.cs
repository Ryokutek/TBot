using Newtonsoft.Json;
using TBot.Core.RequestOptions.Reply.MarkumParameters.Keyboards;

namespace TBot.Core.RequestOptions.InlineResults;

public abstract class InlineQueryResult(string id)
{
    [JsonProperty("type")]
    public abstract string Type { get; }

    [JsonProperty("id")]
    public string Id { get; set; } = id;

    [JsonProperty("reply_markup", NullValueHandling = NullValueHandling.Ignore)]
    public InlineKeyboardMarkup? ReplyMarkup { get; set; }
}
