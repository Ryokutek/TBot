using TBot.Core.RequestOptions.Structure;
using TBot.Dto.Types;

namespace TBot.Core.RequestOptions;

public class GetChatMemberOptions(ChatIdentifier chatId, long userId) : BaseOptions
{
    [QueryParameter("chat_id", Required = true)]
    public ChatIdentifier ChatId { get; set; } = chatId;

    [QueryParameter("user_id", Required = true)]
    public long UserId { get; set; } = userId;
}
