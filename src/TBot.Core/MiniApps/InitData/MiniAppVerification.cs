using System.Diagnostics.CodeAnalysis;

namespace TBot.Core.MiniApps.InitData;

public sealed class MiniAppVerification
{
    private MiniAppVerification(MiniAppInitDataStatus status, MiniAppInitData? initData)
    {
        Status = status;
        InitData = initData;
    }

    public MiniAppInitDataStatus Status { get; }
    public MiniAppInitData? InitData { get; }

    [MemberNotNullWhen(true, nameof(InitData))]
    public bool IsValid => InitData is not null;

    public static MiniAppVerification Valid(MiniAppInitData initData)
    {
        return new MiniAppVerification(MiniAppInitDataStatus.Valid, initData);
    }

    public static MiniAppVerification Rejected(MiniAppInitDataStatus status)
    {
        if (status == MiniAppInitDataStatus.Valid) {
            throw new ArgumentException("Rejected verification cannot have the valid status", nameof(status));
        }

        return new MiniAppVerification(status, null);
    }
}
