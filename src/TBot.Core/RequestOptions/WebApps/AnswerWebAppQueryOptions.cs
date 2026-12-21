using TBot.Core.RequestOptions.InlineResults;
using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestOptions.WebApps;

public class AnswerWebAppQueryOptions(string webAppQueryId, InlineQueryResult result) : BaseOptions
{
    [QueryParameter("web_app_query_id", Required = true)]
    public string WebAppQueryId { get; set; } = webAppQueryId;

    [QueryParameter("result", Required = true, IsJson = true)]
    public InlineQueryResult Result { get; set; } = result;
}
