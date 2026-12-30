using TBot.Core.RequestOptions.Reply.MarkumParameters.Buttons;
using TBot.Core.RequestOptions.Reply.MarkumParameters.Keyboards;

namespace TestApp.InlineMode;

public static class InlineGreetingKeyboard
{
    public static InlineKeyboardMarkup Create()
    {
        var keyboard = new InlineKeyboardMarkup();
        keyboard.Add(new InlineKeyboardButton { Text = "TBot", Url = "https://github.com/Ryokutek/TBot" });
        return keyboard;
    }
}
