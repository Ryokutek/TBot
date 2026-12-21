using Newtonsoft.Json;

namespace TBot.Core.RequestOptions.WebApps;

public class WebAppInfo(string url)
{
    [JsonProperty("url")]
    public string Url { get; set; } = url;
}
