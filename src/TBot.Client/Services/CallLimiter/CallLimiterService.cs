using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TBot.Core.CallLimiter;
using TBot.Core.CallLimiter.Interfaces;
using TBot.Core.ConfigureOptions;
using TBot.Core.RequestManagement;
using TBot.Core.TBot.Interfaces;
using TBot.Dto.Responses;

namespace TBot.Client.Services.CallLimiter;

public class CallLimiterService(
    ITBotStore botStore,
    IOptions<CallLimiterOptions> limiterOptions,
    TimeProvider timeProvider,
    ILogger<ICallLimiterService>? logger = null) : ICallLimiterService
{
    private const string AllRequestsKey = "all";
    private static readonly TimeSpan RequestsInterval = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan LockRetryDelay = TimeSpan.FromMilliseconds(10);

    private readonly CallLimiterOptions _options = limiterOptions.Value;

    public async Task WaitAsync(TelegramRequest request, CancellationToken cancellationToken = default)
    {
        if (request is { IsGroupChat: true, MessageCount: > 0 }) {
            await WaitAsync(request.ChatId, request.MessageCount, _options.MaxCalls, _options.CallsInterval, cancellationToken);
        }

        await WaitAsync(AllRequestsKey, 1, _options.MaxRequestsPerSecond, RequestsInterval, cancellationToken);
    }

    public TimeSpan? GetRetryDelay<TResultDto>(ResponseDto<TResultDto> response, int attempt)
    {
        if (response.ErrorCode != (int)HttpStatusCode.TooManyRequests || attempt >= _options.MaxRetries) {
            return null;
        }

        if (response.ResponseParameters?.RetryAfter is not { } seconds) {
            return null;
        }

        var delay = TimeSpan.FromSeconds(seconds);
        return delay <= _options.MaxRetryAfter ? delay : null;
    }

    private async Task WaitAsync(string limitKey, int callCount, int maxCalls, TimeSpan interval, CancellationToken cancellationToken)
    {
        var storeKey = $"{limitKey}:{nameof(CallLimitContext)}";
        var callTime = await ReserveAsync(storeKey, callCount, Math.Max(1, maxCalls), interval, cancellationToken);

        var delay = callTime - timeProvider.GetUtcNow();
        if (delay <= TimeSpan.Zero) {
            return;
        }

        logger?.LogDebug("Sending request blocked. WaitInterval: {WaitInterval}. CallLimiterKey: {CallLimiterKey}", delay, limitKey);
        await Task.Delay(delay, timeProvider, cancellationToken);
    }

    private async Task<DateTimeOffset> ReserveAsync(
        string storeKey,
        int callCount,
        int maxCalls,
        TimeSpan interval,
        CancellationToken cancellationToken)
    {
        await TakeLockAsync(storeKey, cancellationToken);
        try {
            var now = timeProvider.GetUtcNow();
            var context = await botStore.GetAsync<CallLimitContext>(storeKey) ?? new CallLimitContext();
            var callTime = context.Reserve(callCount, maxCalls, interval, now);
            await botStore.SetAsync(storeKey, context, callTime - now + interval);
            return callTime;
        }
        finally {
            await botStore.LockReleaseAsync(storeKey);
        }
    }

    private async Task TakeLockAsync(string storeKey, CancellationToken cancellationToken)
    {
        while (!await botStore.LockTakeAsync(storeKey)) {
            await Task.Delay(LockRetryDelay, timeProvider, cancellationToken);
        }
    }
}
