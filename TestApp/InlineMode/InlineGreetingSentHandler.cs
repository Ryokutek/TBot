using TBot.Core.RequestOptions;
using TBot.Core.TBot.Interfaces;
using TBot.Core.UpdateEngine;

namespace TestApp.InlineMode;

public class InlineGreetingSentHandler(ITBotClient botClient) : UpdateHandlerBase
{
    protected override async Task HandleAsync(CancellationToken cancellationToken)
    {
        if (UpdateDto.ChosenInlineResult?.InlineMessageId is not { } inlineMessageId) {
            return;
        }

        await botClient.EditInlineMessageTextAsync(
            new EditInlineMessageTextOptions(inlineMessageId, "<b>Hello from TBot!</b>")
            {
                ParseMode = ParseMode.Html,
                LinkPreviewOptions = new LinkPreviewOptions { IsDisabled = true },
                ReplyMarkup = InlineGreetingKeyboard.Create()
            },
            cancellationToken);
    }
}
