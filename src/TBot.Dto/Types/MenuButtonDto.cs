using System.Text.Json.Serialization;

namespace TBot.Dto.Types;

/// <summary>
/// This object describes the bot's menu button in a private chat. It should be one of
/// </summary>
public class MenuButtonDto
{
	[JsonPropertyName("type")]
	public string Type { get; set; } = null!;

	[JsonPropertyName("text")]
	public string? Text { get; set; }

	[JsonPropertyName("web_app")]
	public WebAppInfoDto? WebApp { get; set; }
}