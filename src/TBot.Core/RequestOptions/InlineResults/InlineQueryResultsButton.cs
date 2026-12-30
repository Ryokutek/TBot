using Newtonsoft.Json;
using TBot.Core.RequestOptions.WebApps;

namespace TBot.Core.RequestOptions.InlineResults;

public class InlineQueryResultsButton
{
    private InlineQueryResultsButton(string text, WebAppInfo? webApp = null, string? startParameter = null)
    {
        Text = text;
        WebAppInfo = webApp;
        StartParameter = startParameter;
    }

    [JsonProperty("text")]
    public string Text { get; }

    [JsonProperty("web_app", NullValueHandling = NullValueHandling.Ignore)]
    public WebAppInfo? WebAppInfo { get; }

    [JsonProperty("start_parameter", NullValueHandling = NullValueHandling.Ignore)]
    public string? StartParameter { get; }

    public static InlineQueryResultsButton WebApp(string text, string url)
    {
        return new InlineQueryResultsButton(text, webApp: new WebAppInfo(url));
    }

    public static InlineQueryResultsButton Start(string text, string startParameter)
    {
        return new InlineQueryResultsButton(text, startParameter: startParameter);
    }
}
