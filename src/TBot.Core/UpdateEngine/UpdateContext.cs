using TBot.Dto.Updates;

namespace TBot.Core.UpdateEngine;

public class UpdateContext
{
    public UpdateDto UpdateDto { get; }
    public long UserId { get;  }
    public long ChatId { get; }
    public long UpdateId { get;  }
    public string? BotUsername { get; }
    
    private UpdateContext(UpdateDto updateDto, long userId, long chatId, long updateId, string? botUsername)
    {
        BotUsername = botUsername;
        UpdateDto = updateDto;
        UserId = userId;
        ChatId = chatId;
        UpdateId = updateId;
    }

    public static UpdateContext Create(UpdateDto updateDto, string? botUsername = null)
    {
        var userId = ExtractUserId(updateDto);

        return new UpdateContext(
            updateDto,
            userId,
            ExtractChatId(updateDto) ?? userId,
            ExtractUpdateId(updateDto),
            botUsername);
    }
    
    private static long ExtractUserId(UpdateDto update)
        => update.Message?.From?.Id
           ?? update.EditedMessage?.From?.Id
           ?? update.CallbackQuery?.From?.Id
           ?? update.InlineQuery?.From?.Id
           ?? update.ChosenInlineResult?.From?.Id
           ?? update.ShippingQuery?.From?.Id
           ?? update.PreCheckoutQuery?.From?.Id
           ?? update.PollAnswer?.User?.Id
           ?? update.MyChatMember?.From?.Id
           ?? update.ChatMember?.From?.Id
           ?? update.ChatJoinRequest?.From?.Id
           ?? 0;
    
    private static long ExtractUpdateId(UpdateDto update) => update.UpdateId;

    private static long? ExtractChatId(UpdateDto update)
        => update.Message?.Chat?.Id
           ?? update.EditedMessage?.Chat?.Id
           ?? update.ChannelPost?.Chat?.Id
           ?? update.EditedChannelPost?.Chat?.Id
           ?? update.CallbackQuery?.Message?.Chat?.Id
           ?? update.MyChatMember?.Chat?.Id
           ?? update.ChatMember?.Chat?.Id
           ?? update.ChatJoinRequest?.Chat?.Id;
}
