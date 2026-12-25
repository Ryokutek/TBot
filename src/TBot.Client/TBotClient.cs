using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TBot.Core.CallLimiter.Interfaces;
using TBot.Core.ConfigureOptions;
using TBot.Core.RequestManagement;
using TBot.Core.RequestManagement.Interfaces;
using TBot.Core.RequestManagement.Models;
using TBot.Core.RequestOptions;
using TBot.Core.RequestOptions.Menu;
using TBot.Core.RequestOptions.Stickers;
using TBot.Core.RequestOptions.Structure;
using TBot.Core.RequestOptions.WebApps;
using TBot.Core.RequestOptions.Webhook;
using TBot.Core.TBot.Interfaces;
using TBot.Dto.InlineModes;
using TBot.Dto.MiniApps;
using TBot.Dto.Responses;
using TBot.Dto.Stikers;
using TBot.Dto.Types;
using TBot.Dto.Updates;

namespace TBot.Client;

// ReSharper disable once InconsistentNaming
public class TBotClient(
    ILogger<ITBotClient>? logger,
    IOptions<TBotOptions> botOptions,
    IRequestService requestService,
    ICallLimiterService? callLimiter = null) : ITBotClient
{
    private readonly TBotOptions _botOptions = botOptions.Value;

    public Task<ResponseDto<UserDto>> GetMeAsync(CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/getMe", new List<QueryParameter>());
        return SendAsync<UserDto>(request, cancellationToken);
    }

    public Task<ResponseDto<WebhookInfoDto>> GetWebhookInfoAsync(CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/getWebhookInfo", new List<QueryParameter>());
        return SendAsync<WebhookInfoDto>(request, cancellationToken);
    }

    public Task<ResponseDto<bool>> SetWebhookAsync(SetWebhookOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/setWebhook", options);
        return SendAsync<bool>(request, cancellationToken);
    }

    public Task<ResponseDto<bool>> DeleteWebhookAsync(DeleteWebhookOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/deleteWebhook", options);
        return SendAsync<bool>(request, cancellationToken);
    }

    public Task<ResponseDto<List<MessageDto>>> SendMediaGroupAsync(SendMediaGroupOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/sendMediaGroup", options);
        return SendAsync<List<MessageDto>>(request, cancellationToken);
    }
    
    public Task<ResponseDto<MessageDto>> SendPhotoAsync(SendPhotoOptions options, CancellationToken cancellationToken = default)
    {
        return SendBaseRequestAsync("/sendPhoto", options, cancellationToken);
    }
    
    public Task<ResponseDto<MessageDto>> SendVideoAsync(SendVideoOptions options, CancellationToken cancellationToken = default)
    {
        return SendBaseRequestAsync("/sendVideo", options, cancellationToken);
    }

    public Task<ResponseDto<MessageDto>> SendStickerAsync(SendStickersOptions options, CancellationToken cancellationToken = default)
    {
        return SendBaseRequestAsync("/sendSticker", options, cancellationToken);
    }

    public Task<ResponseDto<StickerSetDto>> GetStickerSetAsync(GetStickerSetOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/getStickerSet", options);
        return SendAsync<StickerSetDto>(request, cancellationToken);
    }

    public Task<ResponseDto<bool>> DeleteMessagesAsync(DeleteMessagesOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/deleteMessages", options);
        return SendAsync<bool>(request, cancellationToken);
    }
    
    public Task<ResponseDto<bool>> DeleteMessageAsync(DeleteMessageOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/deleteMessage", options);
        return SendAsync<bool>(request, cancellationToken);
    }
    
    public Task<ResponseDto<MessageDto>> SendMessageAsync(SendMessageOptions options, CancellationToken cancellationToken = default)
    {
        return SendBaseRequestAsync("/sendMessage", options, cancellationToken);
    }

    public Task<ResponseDto<MessageDto>> EditMessageTextAsync(EditMessageTextOptions options, CancellationToken cancellationToken = default)
    {
        return SendBaseRequestAsync("/editMessageText", options, cancellationToken);
    }

    public Task<ResponseDto<bool>> AnswerCallbackQueryAsync(AnswerCallbackQueryOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/answerCallbackQuery", options);
        return SendAsync<bool>(request, cancellationToken);
    }

    public Task<ResponseDto<ChatMemberDto>> GetChatMemberAsync(GetChatMemberOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/getChatMember", options);
        return SendAsync<ChatMemberDto>(request, cancellationToken);
    }

    public Task<ResponseDto<bool>> SetMyCommandsAsync(SetMyCommandsOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/setMyCommands", options);
        return SendAsync<bool>(request, cancellationToken);
    }

    public Task<ResponseDto<bool>> SetChatMenuButtonAsync(SetChatMenuButtonOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/setChatMenuButton", options);
        return SendAsync<bool>(request, cancellationToken);
    }

    public Task<ResponseDto<MenuButtonDto>> GetChatMenuButtonAsync(GetChatMenuButtonOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/getChatMenuButton", options);
        return SendAsync<MenuButtonDto>(request, cancellationToken);
    }

    public Task<ResponseDto<SentWebAppMessageDto>> AnswerWebAppQueryAsync(AnswerWebAppQueryOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/answerWebAppQuery", options);
        return SendAsync<SentWebAppMessageDto>(request, cancellationToken);
    }

    public Task<ResponseDto<PreparedInlineMessageDto>> SavePreparedInlineMessageAsync(SavePreparedInlineMessageOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/savePreparedInlineMessage", options);
        return SendAsync<PreparedInlineMessageDto>(request, cancellationToken);
    }

    private Task<ResponseDto<MessageDto>> SendBaseRequestAsync(string endpoint, BaseOptions options, CancellationToken cancellationToken)
    {
        var request = RequestDescriptor.CreatePost(endpoint, options);
        return SendAsync<MessageDto>(request, cancellationToken);
    }
    
    public Task<ResponseDto<List<UpdateDto>>> GetUpdateAsync(GetUpdateOptions options, CancellationToken cancellationToken = default)
    {
        var request = RequestDescriptor.CreatePost("/getUpdates", options);
        return SendAsync<List<UpdateDto>>(request, cancellationToken);
    }
    
    public async Task<ResponseDto<TResponseDto>> SendAsync<TResponseDto>(RequestDescriptor request, CancellationToken cancellationToken = default)
    {
        for (var attempt = 0; ; attempt++) {
            var response = await ExecuteAsync<TResponseDto>(request, cancellationToken);
            if (response.StatusOk) {
                return response;
            }

            var retryDelay = callLimiter?.GetRetryDelay(response, attempt);
            if (retryDelay is null || !request.TryRewind()) {
                logger?.LogWarning(
                    "Telegram rejected request. Endpoint: {Endpoint}, ChatId: {ChatId}, ErrorCode: {ErrorCode}, Description: {Description}",
                    request.Endpoint, FindChatId(request), response.ErrorCode, response.Description);
                return response;
            }

            logger?.LogWarning(
                "Telegram rate limit hit, retrying. Endpoint: {Endpoint}, ChatId: {ChatId}, Delay: {Delay}, Attempt: {Attempt}",
                request.Endpoint, FindChatId(request), retryDelay.Value, attempt + 1);
            await Task.Delay(retryDelay.Value, cancellationToken);
        }
    }

    public async Task<HttpResponseMessage> SendAsync(RequestDescriptor request, CancellationToken cancellationToken = default)
    {
        var telegramRequest = TelegramRequest.Create(_botOptions.Token, request);
        if (callLimiter is not null) {
            await callLimiter.WaitAsync(telegramRequest, cancellationToken);
        }

        return await requestService.SendAsync(telegramRequest.Build(), cancellationToken);
    }

    private async Task<ResponseDto<TResponseDto>> ExecuteAsync<TResponseDto>(RequestDescriptor request, CancellationToken cancellationToken)
    {
        logger?.LogDebug("Request execution started. Method: {HttpMethod}. Endpoint: {Endpoint}.", request.Method, request.Endpoint);

        var watch = Stopwatch.StartNew();
        using var response = await SendAsync(request, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
        var responseDto = JsonSerializer.Deserialize<ResponseDto<TResponseDto>>(responseBody);

        logger?.LogDebug(
            "Request completed. StatusCode: {StatusCode}. Time: {ElapsedMilliseconds} ms. Description: {Description}.",
            response.StatusCode, watch.ElapsedMilliseconds, responseDto?.Description);

        return responseDto ?? throw new Exception($"Couldn't deserialize an response dto. ResponseBody: {responseBody}");
    }

    private static object? FindChatId(RequestDescriptor request)
    {
        return request.QueryParameters.FirstOrDefault(parameter => parameter.Key == "chat_id")?.Value;
    }
}
