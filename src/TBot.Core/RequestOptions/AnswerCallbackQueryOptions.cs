using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestOptions;

public class AnswerCallbackQueryOptions(string callbackQueryId) : BaseOptions
{
    [QueryParameter("callback_query_id", Required = true)]
    public string CallbackQueryId { get; set; } = callbackQueryId;

    [QueryParameter("text")]
    public string? Text { get; set; }

    [QueryParameter("show_alert")]
    public bool ShowAlert { get; set; }

    [QueryParameter("url")]
    public string? Url { get; set; }

    [QueryParameter("cache_time")]
    public int CacheTime { get; set; }
}
