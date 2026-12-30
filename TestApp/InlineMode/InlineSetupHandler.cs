using TBot.Core.RequestOptions;
using TBot.Core.TBot.Interfaces;
using TBot.Core.UpdateEngine;

namespace TestApp.InlineMode;

public class InlineSetupHandler(ITBotClient botClient) : UpdateHandlerBase
{
    protected override async Task HandleAsync(CancellationToken cancellationToken)
    {
        var response = await botClient.SetMySettingsAsync(
            new SetMySettingsOptions
            {
                SupportsInlineQueries = true,
                InlineQueryPlaceholder = "Pick a greeting",
                InlineFeedbackShareDenominator = 1
            },
            cancellationToken);

        var text = response.Result ? "Inline mode is on" : $"Inline mode is not changed: {response.Description}";
        await botClient.SendMessageAsync(new SendMessageOptions(ChatId, text), cancellationToken);
    }
}
