using TBot.Core.RequestManagement;
using TBot.Core.RequestOptions;
using TBot.Core.RequestOptions.Menu;
using TBot.Core.RequestOptions.Stickers;
using TBot.Core.RequestOptions.WebApps;
using TBot.Core.RequestOptions.Webhook;
using TBot.Dto.InlineModes;
using TBot.Dto.MiniApps;
using TBot.Dto.Responses;
using TBot.Dto.Stikers;
using TBot.Dto.Types;
using TBot.Dto.Updates;

namespace TBot.Core.TBot.Interfaces;

public interface ITBotClient
{
    Task<ResponseDto<UserDto>> GetMeAsync(CancellationToken cancellationToken = default);
    Task<ResponseDto<WebhookInfoDto>> GetWebhookInfoAsync(CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> SetWebhookAsync(SetWebhookOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> DeleteWebhookAsync(DeleteWebhookOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> DeleteMessageAsync(DeleteMessageOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> DeleteMessagesAsync(DeleteMessagesOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<List<MessageDto>>> SendMediaGroupAsync(SendMediaGroupOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<MessageDto>> SendPhotoAsync(SendPhotoOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<MessageDto>> SendVideoAsync(SendVideoOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<MessageDto>> SendStickerAsync(SendStickersOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<StickerSetDto>> GetStickerSetAsync(GetStickerSetOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<MessageDto>> SendMessageAsync(SendMessageOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<MessageDto>> EditMessageTextAsync(EditMessageTextOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> AnswerCallbackQueryAsync(AnswerCallbackQueryOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<ChatMemberDto>> GetChatMemberAsync(GetChatMemberOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> SetMyCommandsAsync(SetMyCommandsOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> SetChatMenuButtonAsync(SetChatMenuButtonOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<MenuButtonDto>> GetChatMenuButtonAsync(GetChatMenuButtonOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<SentWebAppMessageDto>> AnswerWebAppQueryAsync(AnswerWebAppQueryOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<PreparedInlineMessageDto>> SavePreparedInlineMessageAsync(SavePreparedInlineMessageOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<List<UpdateDto>>> GetUpdateAsync(GetUpdateOptions options, CancellationToken cancellationToken = default);

    Task<ResponseDto<bool>> AnswerInlineQueryAsync(AnswerInlineQueryOptions options, CancellationToken cancellationToken = default)
    {
        return SendAsync<bool>(RequestDescriptor.CreatePost("/answerInlineQuery", options), cancellationToken);
    }

    Task<ResponseDto<bool>> EditInlineMessageTextAsync(EditInlineMessageTextOptions options, CancellationToken cancellationToken = default)
    {
        return SendAsync<bool>(RequestDescriptor.CreatePost("/editMessageText", options), cancellationToken);
    }

    Task<ResponseDto<bool>> SetMySettingsAsync(SetMySettingsOptions options, CancellationToken cancellationToken = default)
    {
        return SendAsync<bool>(RequestDescriptor.CreatePost("/setMySettings", options), cancellationToken);
    }

    Task<ResponseDto<TResponseDto>> SendAsync<TResponseDto>(RequestDescriptor request, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> SendAsync(RequestDescriptor request, CancellationToken cancellationToken = default);
}
