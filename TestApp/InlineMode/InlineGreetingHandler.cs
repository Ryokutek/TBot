using TBot.Core.RequestOptions;
using TBot.Core.RequestOptions.InlineResults;
using TBot.Core.RequestOptions.InlineResults.Contents;
using TBot.Core.TBot.Interfaces;
using TBot.Core.UpdateEngine;
using TBot.Core.UpdateEngine.Triggers;

namespace TestApp.InlineMode;

public class InlineGreetingHandler(ITBotClient botClient) : UpdateHandlerBase
{
    public const string Route = "greeting";

    protected override async Task HandleAsync(CancellationToken cancellationToken)
    {
        var query = UpdateDto.InlineQuery!;
        var content = new InputTextMessageContent("<b>Greeting is on its way</b>")
        {
            ParseMode = ParseMode.Html,
            LinkPreviewOptions = new LinkPreviewOptions { IsDisabled = true }
        };
        var article = new InlineQueryResultArticle($"{Route}{CallbackTrigger<InlineGreetingHandler>.ArgumentSeparator}{UpdateId}", "Send a greeting", content)
        {
            Description = $"Chat type: {query.ChatType}",
            ReplyMarkup = InlineGreetingKeyboard.Create()
        };

        await botClient.AnswerInlineQueryAsync(
            new AnswerInlineQueryOptions(query.Id, [article]) { CacheTime = 0, IsPersonal = true },
            cancellationToken);
    }
}
