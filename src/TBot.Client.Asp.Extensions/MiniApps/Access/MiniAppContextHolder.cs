using TBot.Core.MiniApps;

namespace TBot.Client.Asp.Extensions.MiniApps.Access;

internal sealed class MiniAppContextHolder
{
    private MiniAppContext? _context;

    public MiniAppContext Context
    {
        get => _context ?? throw new InvalidOperationException(
            "MiniAppContext is available only inside Mini App actions and endpoints marked with RequireMiniApp()");
        set => _context = value;
    }
}
