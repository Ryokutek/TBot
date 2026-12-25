using TBot.Core.RequestManagement;
using TBot.Dto.Responses;

namespace TBot.Core.CallLimiter.Interfaces;

public interface ICallLimiterService
{
    Task WaitAsync(TelegramRequest request, CancellationToken cancellationToken = default);
    TimeSpan? GetRetryDelay<TResultDto>(ResponseDto<TResultDto> response, int attempt);
}
