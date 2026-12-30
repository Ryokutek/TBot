namespace TBot.Core.ConfigureOptions;

public class MiniAppOptions
{
    public const string OptionsName = "MiniAppOptions";

    public string? Url { get; set; }
    public string? ShortName { get; set; }
    public string ApiPath { get; set; } = "/tbot/miniapp";
    public TimeSpan InitDataLifetime { get; set; } = TimeSpan.FromHours(24);
    public int MaxPayloadBytes { get; set; } = 256 * 1024;
    public TimeSpan StreamHeartbeat { get; set; } = TimeSpan.FromSeconds(15);
}
