using TBot.Core.MiniApps.Launch;
using TBot.Core.RequestOptions.Menu;
using TBot.Core.RequestOptions.Reply.MarkumParameters.Buttons;

namespace TBot.Core.MiniApps.Interfaces;

public interface IMiniAppLauncher
{
    string Page(string? path = null);
    string Link(string? startParam = null, MiniAppMode mode = MiniAppMode.Default);
    InlineKeyboardButton Button(string text, string? path = null);
    InlineKeyboardButton LinkButton(string text, string? startParam = null, MiniAppMode mode = MiniAppMode.Default);
    KeyboardButton ReplyButton(string text, string? path = null);
    MenuButton MenuButton(string text, string? path = null);
}
