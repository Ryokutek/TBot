using Microsoft.Extensions.DependencyInjection;
using TBot.Core.LongPolling.Interfaces;
using TBot.Core.UpdateEngine;
using TBot.Core.UpdateEngine.Interfaces;
using TBot.Dto.Updates;

namespace TBot.Client.Asp.Extensions;

// ReSharper disable once InconsistentNaming
public class TBotLongPollingBuilder(IServiceProvider serviceProvider)
{
    public IServiceProvider With(Func<IServiceProvider, UpdateDto, Task> updateAction, CancellationToken? cancellationToken = null)
    {
        var service = serviceProvider.GetRequiredService<ILongPollingService>();
        service.StartPolling(dto => updateAction(serviceProvider, dto), cancellationToken);
        return serviceProvider;
    }
    
    public IServiceProvider WithUpdateEngine(CancellationToken? cancellationToken = null)
    {
        var longPollingService = serviceProvider.GetRequiredService<ILongPollingService>();
        
        longPollingService.StartPolling(async update =>
        {
            await using var scope = serviceProvider.CreateAsyncScope();
            var updateEngine = scope.ServiceProvider.GetRequiredService<IUpdateEngineService>();
            await updateEngine.ExecuteAsync(update, cancellationToken ?? CancellationToken.None);
        }, cancellationToken);
        
        return serviceProvider;
    }
}