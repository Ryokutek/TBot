namespace TBot.Core.CallLimiter;

public class CallLimitContext
{
    public List<DateTimeOffset> Calls { get; set; } = [];

    public DateTimeOffset Reserve(int callCount, int maxCalls, TimeSpan interval, DateTimeOffset now)
    {
        Calls.RemoveAll(call => call + interval <= now);

        var callTime = now;
        for (var i = 0; i < callCount; i++) {
            if (Calls.Count >= maxCalls) {
                var released = Calls[^maxCalls] + interval;
                callTime = released > callTime ? released : callTime;
            }

            Calls.Add(callTime);
        }

        return callTime;
    }
}
