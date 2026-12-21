using TBot.Core.MiniApps.InitData;

namespace TBot.Core.MiniApps.Interfaces;

public interface IMiniAppInitDataVerifier
{
    MiniAppVerification Verify(string? rawInitData);
}
