using Microsoft.Extensions.DependencyInjection;
using TBot.Core.UpdateEngine;
using TBot.Core.UpdateEngine.Interfaces;
using TBot.Dto.Updates;

namespace TBot.Client.Services.UpdateEngine;

public class UpdateEngineService(
    IServiceProvider serviceProvider,
    IEnumerable<IUpdateTrigger> updateTriggers,
    UpdateFallback? fallback = null,
    BotIdentity? botIdentity = null) : IUpdateEngineService
{
    public async Task ExecuteAsync(UpdateDto updateDto, CancellationToken cancellationToken = default)
    {
        var context = UpdateContext.Create(updateDto, botIdentity?.Username);
        var handlerTypes = await FindHandlerTypesAsync(context, cancellationToken);

        foreach (var handlerType in handlerTypes)
        {
            var handler = (IUpdateHandler)ActivatorUtilities
                .GetServiceOrCreateInstance(serviceProvider, handlerType);

            await handler.ExecuteAsync(context, cancellationToken);
        }
    }

    private async Task<List<Type>> FindHandlerTypesAsync(UpdateContext context, CancellationToken cancellationToken)
    {
        var handlerTypes = new List<Type>();

        foreach (var trigger in updateTriggers)
        {
            if (await trigger.CheckAsync(context, cancellationToken))
                handlerTypes.Add(trigger.HandlerType);
        }

        if (handlerTypes.Count == 0 && fallback is not null)
            handlerTypes.Add(fallback.HandlerType);

        return handlerTypes;
    }
}
