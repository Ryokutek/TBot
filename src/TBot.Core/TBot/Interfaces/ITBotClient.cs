using TBot.Core.RequestManagement;
using TBot.Core.RequestOptions;
using TBot.Core.RequestOptions.Webhook;
using TBot.Dto.Responses;
using TBot.Dto.Types;
using TBot.Dto.Updates;

namespace TBot.Core.TBot.Interfaces;

public interface ITBotClient
{
    Task<ResponseDto<UserDto>> GetMeAsync(CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> DeleteWebhookAsync(DeleteWebhookOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> DeleteMessageAsync(DeleteMessageOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> DeleteMessagesAsync(DeleteMessagesOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<List<MessageDto>>> SendMediaGroupAsync(SendMediaGroupOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<MessageDto>> SendPhotoAsync(SendPhotoOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<MessageDto>> SendVideoAsync(SendVideoOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<MessageDto>> SendMessageAsync(SendMessageOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<MessageDto>> EditMessageTextAsync(EditMessageTextOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> AnswerCallbackQueryAsync(AnswerCallbackQueryOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<ChatMemberDto>> GetChatMemberAsync(GetChatMemberOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<bool>> SetMyCommandsAsync(SetMyCommandsOptions options, CancellationToken cancellationToken = default);
    Task<ResponseDto<List<UpdateDto>>> GetUpdateAsync(GetUpdateOptions options, CancellationToken cancellationToken = default);

    Task<ResponseDto<TResponseDto>> SendAsync<TResponseDto>(RequestDescriptor request, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> SendAsync(RequestDescriptor request, CancellationToken cancellationToken = default);
}
