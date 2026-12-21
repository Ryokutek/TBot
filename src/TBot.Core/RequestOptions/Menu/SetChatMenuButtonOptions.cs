using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestOptions.Menu;

public class SetChatMenuButtonOptions(MenuButton menuButton) : BaseOptions
{
    [QueryParameter("chat_id")]
    public long? ChatId { get; set; }

    [QueryParameter("menu_button", Required = true, IsJson = true)]
    public MenuButton MenuButton { get; set; } = menuButton;
}
