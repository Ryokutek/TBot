using TBot.Core.RequestOptions.InlineResults;
using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestOptions.WebApps;

public class SavePreparedInlineMessageOptions(long userId, InlineQueryResult result) : BaseOptions
{
    [QueryParameter("user_id", Required = true)]
    public long UserId { get; set; } = userId;

    [QueryParameter("result", Required = true, IsJson = true)]
    public InlineQueryResult Result { get; set; } = result;

    [QueryParameter("allow_user_chats")]
    public bool AllowUserChats { get; set; }

    [QueryParameter("allow_bot_chats")]
    public bool AllowBotChats { get; set; }

    [QueryParameter("allow_group_chats")]
    public bool AllowGroupChats { get; set; }

    [QueryParameter("allow_channel_chats")]
    public bool AllowChannelChats { get; set; }
}
