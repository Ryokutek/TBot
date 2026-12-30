using Newtonsoft.Json;

namespace TBot.Core.RequestOptions;

public class LinkPreviewOptions
{
    [JsonProperty("is_disabled", NullValueHandling = NullValueHandling.Ignore)]
    public bool? IsDisabled { get; set; }

    [JsonProperty("url", NullValueHandling = NullValueHandling.Ignore)]
    public string? Url { get; set; }

    [JsonProperty("prefer_small_media", NullValueHandling = NullValueHandling.Ignore)]
    public bool? PreferSmallMedia { get; set; }

    [JsonProperty("prefer_large_media", NullValueHandling = NullValueHandling.Ignore)]
    public bool? PreferLargeMedia { get; set; }

    [JsonProperty("show_above_text", NullValueHandling = NullValueHandling.Ignore)]
    public bool? ShowAboveText { get; set; }
}
