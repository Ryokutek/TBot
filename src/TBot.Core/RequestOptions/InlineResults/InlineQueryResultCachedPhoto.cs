using Newtonsoft.Json;

namespace TBot.Core.RequestOptions.InlineResults;

public class InlineQueryResultCachedPhoto(string id, string photoFileId) : InlineQueryResultPhotoBase(id)
{
    [JsonProperty("photo_file_id")]
    public string PhotoFileId { get; set; } = photoFileId;
}
