using Newtonsoft.Json;
using TBot.Core.RequestOptions.WebApps;

namespace TBot.Core.RequestOptions.Menu;

public class MenuButton
{
    private MenuButton(string type, string? text = null, WebAppInfo? webApp = null)
    {
        Type = type;
        Text = text;
        WebAppInfo = webApp;
    }

    [JsonProperty("type")]
    public string Type { get; }

    [JsonProperty("text", NullValueHandling = NullValueHandling.Ignore)]
    public string? Text { get; }

    [JsonProperty("web_app", NullValueHandling = NullValueHandling.Ignore)]
    public WebAppInfo? WebAppInfo { get; }

    public static MenuButton Default()
    {
        return new MenuButton("default");
    }

    public static MenuButton Commands()
    {
        return new MenuButton("commands");
    }

    public static MenuButton WebApp(string text, string url)
    {
        return new MenuButton("web_app", text, new WebAppInfo(url));
    }
}
