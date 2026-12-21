using Newtonsoft.Json;

namespace TBot.Core.RequestOptions.Commands;

public class BotCommand(string command, string description)
{
    [JsonProperty("command")]
    public string Command { get; set; } = command;

    [JsonProperty("description")]
    public string Description { get; set; } = description;
}
