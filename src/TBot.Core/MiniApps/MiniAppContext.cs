using TBot.Core.MiniApps.InitData;
using TBot.Dto.MiniApps;

namespace TBot.Core.MiniApps;

public sealed class MiniAppContext(MiniAppInitData initData)
{
    public MiniAppInitData InitData { get; } = initData;
    public MiniAppUserDto User => InitData.User;
    public long UserId => InitData.User.Id;
    public string? StartParam => InitData.StartParam;
    public string? QueryId => InitData.QueryId;
}
