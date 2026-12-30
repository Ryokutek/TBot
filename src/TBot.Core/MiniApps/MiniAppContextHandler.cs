using TBot.Core.MiniApps.InitData;
using TBot.Dto.MiniApps;

namespace TBot.Core.MiniApps;

public abstract class MiniAppContextHandler
{
    protected MiniAppInitData InitData { get; private set; } = null!;
    protected MiniAppUserDto User { get; private set; } = null!;
    protected long UserId { get; private set; }
    protected string? StartParam { get; private set; }

    private protected void SetContext(MiniAppContext context)
    {
        InitData = context.InitData;
        User = context.User;
        UserId = context.UserId;
        StartParam = context.StartParam;
    }
}
