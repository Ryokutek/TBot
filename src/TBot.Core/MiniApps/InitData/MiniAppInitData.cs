using TBot.Dto.MiniApps;

namespace TBot.Core.MiniApps.InitData;

public sealed class MiniAppInitData
{
    public required MiniAppUserDto User { get; init; }
    public required DateTimeOffset AuthDate { get; init; }
    public MiniAppUserDto? Receiver { get; init; }
    public MiniAppChatDto? Chat { get; init; }
    public string? ChatType { get; init; }
    public string? ChatInstance { get; init; }
    public string? StartParam { get; init; }
    public string? QueryId { get; init; }
    public string? ChatJoinRequestQueryId { get; init; }
    public int? CanSendAfterSeconds { get; init; }
}
