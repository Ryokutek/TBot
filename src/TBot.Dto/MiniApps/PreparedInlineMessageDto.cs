using System.Text.Json.Serialization;

namespace TBot.Dto.MiniApps;

public class PreparedInlineMessageDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    [JsonPropertyName("expiration_date")]
    public long ExpirationDate { get; set; }
}
