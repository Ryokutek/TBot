using TBot.Core.RequestOptions.Reply.MarkumParameters.Keyboards;
using TBot.Core.RequestOptions.Structure;
using TBot.Dto.Types;

namespace TBot.Core.RequestOptions;

public class EditMessageTextOptions(ChatIdentifier chatId, int messageId, string text) : BaseOptions
{
    [QueryParameter("chat_id", Required = true)]
    public ChatIdentifier ChatId { get; set; } = chatId;

    [QueryParameter("message_id", Required = true)]
    public int MessageId { get; set; } = messageId;

    [QueryParameter("text", Required = true)]
    public string Text { get; set; } = text;

    [QueryParameter("parse_mode")]
    public ParseMode? ParseMode { get; set; }

    [QueryParameter("entities", IsJson = true)]
    public List<MessageEntityDto>? Entities { get; set; }

    [QueryParameter("disable_web_page_preview")]
    public bool DisableWebPagePreview { get; set; }

    [QueryParameter("reply_markup", IsJson = true)]
    public InlineKeyboardMarkup? ReplyMarkup { get; set; }
}
