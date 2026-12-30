using System.Runtime.CompilerServices;
using TBot.Core.MiniApps.Streams;

namespace TestApp.MiniApp;

public class CounterHandler(ILogger<CounterHandler> logger) : MiniAppStreamHandlerBase<CounterRequest>
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(1);

    protected override Task<MiniAppStreamResult> HandleAsync(CounterRequest request, CancellationToken cancellationToken)
    {
        if (request.From < 0) {
            return Task.FromResult(Fail("negative_start", "Counting starts from zero or above"));
        }

        return Task.FromResult(Open(CountAsync(request.From, cancellationToken)));
    }

    private async IAsyncEnumerable<MiniAppStreamEvent> CountAsync(
        int value,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        try {
            while (true) {
                yield return new MiniAppStreamEvent("tick", new { Value = value++ });
                await Task.Delay(Interval, cancellationToken);
            }
        }
        finally {
            logger.LogInformation("Counter stopped. UserId: {UserId}, NextValue: {NextValue}", UserId, value);
        }
    }
}
