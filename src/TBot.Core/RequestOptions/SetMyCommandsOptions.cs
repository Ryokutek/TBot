using TBot.Core.RequestOptions.Commands;
using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestOptions;

public class SetMyCommandsOptions(List<BotCommand> commands) : BaseOptions
{
    [QueryParameter("commands", Required = true, IsJson = true)]
    public List<BotCommand> Commands { get; set; } = commands;

    [QueryParameter("scope", IsJson = true)]
    public BotCommandScope? Scope { get; set; }

    [QueryParameter("language_code")]
    public string? LanguageCode { get; set; }
}
