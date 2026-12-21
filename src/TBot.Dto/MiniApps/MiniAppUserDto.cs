using System.Text.Json.Serialization;

namespace TBot.Dto.MiniApps;

public class MiniAppUserDto
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("is_bot")]
    public bool? IsBot { get; set; }

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = null!;

    [JsonPropertyName("last_name")]
    public string? LastName { get; set; }

    [JsonPropertyName("username")]
    public string? Username { get; set; }

    [JsonPropertyName("language_code")]
    public string? LanguageCode { get; set; }

    [JsonPropertyName("is_premium")]
    public bool? IsPremium { get; set; }

    [JsonPropertyName("added_to_attachment_menu")]
    public bool? AddedToAttachmentMenu { get; set; }

    [JsonPropertyName("allows_write_to_pm")]
    public bool? AllowsWriteToPm { get; set; }

    [JsonPropertyName("photo_url")]
    public string? PhotoUrl { get; set; }
}
