using System.Diagnostics.CodeAnalysis;
using TBot.Core.MiniApps.Results;

namespace TBot.Core.MiniApps.Streams;

public sealed class MiniAppStreamResult
{
    private MiniAppStreamResult(IAsyncEnumerable<MiniAppStreamEvent>? events, MiniAppResult? refusal)
    {
        Events = events;
        Refusal = refusal;
    }

    public IAsyncEnumerable<MiniAppStreamEvent>? Events { get; }
    public MiniAppResult? Refusal { get; }

    [MemberNotNullWhen(true, nameof(Events))]
    [MemberNotNullWhen(false, nameof(Refusal))]
    public bool IsOpen => Events is not null;

    public static MiniAppStreamResult Open(IAsyncEnumerable<MiniAppStreamEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        return new MiniAppStreamResult(events, null);
    }

    public static MiniAppStreamResult Fail(string error, string? description = null, int statusCode = 400)
    {
        return new MiniAppStreamResult(null, MiniAppResult.Fail(error, description, statusCode));
    }
}
