using Newtonsoft.Json;

namespace TBot.Core.RequestOptions.Commands;

public class BotCommandScope
{
    private BotCommandScope(string type, long? chatId = null, long? userId = null)
    {
        Type = type;
        ChatId = chatId;
        UserId = userId;
    }

    [JsonProperty("type")]
    public string Type { get; }

    [JsonProperty("chat_id", NullValueHandling = NullValueHandling.Ignore)]
    public long? ChatId { get; }

    [JsonProperty("user_id", NullValueHandling = NullValueHandling.Ignore)]
    public long? UserId { get; }

    public static BotCommandScope Default()
    {
        return new BotCommandScope("default");
    }

    public static BotCommandScope AllPrivateChats()
    {
        return new BotCommandScope("all_private_chats");
    }

    public static BotCommandScope AllGroupChats()
    {
        return new BotCommandScope("all_group_chats");
    }

    public static BotCommandScope AllChatAdministrators()
    {
        return new BotCommandScope("all_chat_administrators");
    }

    public static BotCommandScope Chat(long chatId)
    {
        return new BotCommandScope("chat", chatId);
    }

    public static BotCommandScope ChatAdministrators(long chatId)
    {
        return new BotCommandScope("chat_administrators", chatId);
    }

    public static BotCommandScope ChatMember(long chatId, long userId)
    {
        return new BotCommandScope("chat_member", chatId, userId);
    }
}
