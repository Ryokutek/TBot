using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TBot.Core.MiniApps.Interfaces;
using TBot.Core.RequestOptions.Menu;
using TBot.Core.TBot.Interfaces;

namespace TBot.Client.Asp.Extensions.MiniApps.Hosting;

internal sealed class MiniAppMenuButtonHostedService(
    IServiceScopeFactory scopeFactory,
    IMiniAppLauncher launcher,
    MiniAppMenuButton menuButton,
    ILogger<MiniAppMenuButtonHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try {
            await using var scope = scopeFactory.CreateAsyncScope();
            var client = scope.ServiceProvider.GetRequiredService<ITBotClient>();
            var options = new SetChatMenuButtonOptions(launcher.MenuButton(menuButton.Text, menuButton.Path));
            var response = await client.SetChatMenuButtonAsync(options, stoppingToken);

            if (!response.StatusOk) {
                logger.LogWarning(
                    "Telegram rejected the Mini App menu button. ErrorCode: {ErrorCode}, Description: {Description}",
                    response.ErrorCode, response.Description);
                return;
            }

            logger.LogInformation("Mini App menu button published");
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) {
        }
        catch (Exception exception) {
            logger.LogWarning(exception, "Mini App menu button request failed");
        }
    }
}
