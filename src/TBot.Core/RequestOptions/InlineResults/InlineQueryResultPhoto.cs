using Newtonsoft.Json;

namespace TBot.Core.RequestOptions.InlineResults;

public class InlineQueryResultPhoto(string id, string photoUrl, string thumbnailUrl) : InlineQueryResultPhotoBase(id)
{
    [JsonProperty("photo_url")]
    public string PhotoUrl { get; set; } = photoUrl;

    [JsonProperty("thumbnail_url")]
    public string ThumbnailUrl { get; set; } = thumbnailUrl;
}
