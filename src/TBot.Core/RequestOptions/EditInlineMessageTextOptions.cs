using TBot.Core.RequestOptions.Reply.MarkumParameters.Keyboards;
using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestOptions;

public class EditInlineMessageTextOptions(string inlineMessageId, string text) : BaseOptions
{
    [QueryParameter("inline_message_id", Required = true)]
    public string InlineMessageId { get; set; } = inlineMessageId;

    [QueryParameter("text", Required = true)]
    public string Text { get; set; } = text;

    [QueryParameter("parse_mode")]
    public ParseMode? ParseMode { get; set; }

    [QueryParameter("link_preview_options", IsJson = true)]
    public LinkPreviewOptions? LinkPreviewOptions { get; set; }

    [QueryParameter("reply_markup", IsJson = true)]
    public InlineKeyboardMarkup? ReplyMarkup { get; set; }
}
