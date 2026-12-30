using TBot.Core.RequestOptions.InlineResults;
using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestOptions;

public class AnswerInlineQueryOptions(string inlineQueryId, List<InlineQueryResult> results) : BaseOptions
{
    [QueryParameter("inline_query_id", Required = true)]
    public string InlineQueryId { get; set; } = inlineQueryId;

    [QueryParameter("results", Required = true, IsJson = true)]
    public List<InlineQueryResult> Results { get; set; } = results;

    [QueryParameter("cache_time", SendDefault = true)]
    public int? CacheTime { get; set; }

    [QueryParameter("is_personal")]
    public bool IsPersonal { get; set; }

    [QueryParameter("next_offset")]
    public string? NextOffset { get; set; }

    [QueryParameter("button", IsJson = true)]
    public InlineQueryResultsButton? Button { get; set; }
}
