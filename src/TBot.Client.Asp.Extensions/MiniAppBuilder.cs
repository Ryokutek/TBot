using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TBot.Client.Asp.Extensions.MiniApps.Hosting;
using TBot.Core.MiniApps;
using TBot.Core.MiniApps.Interfaces;

namespace TBot.Client.Asp.Extensions;

public class MiniAppBuilder(IServiceCollection serviceCollection)
{
    public MiniAppBuilder AddAction<THandler>(string action) where THandler : class, IMiniAppHandler
    {
        var isTaken = serviceCollection
            .Select(descriptor => descriptor.IsKeyedService ? null : descriptor.ImplementationInstance as MiniAppRoute)
            .Any(route => string.Equals(route?.Action, action, StringComparison.Ordinal));
        if (isTaken) {
            throw new InvalidOperationException($"Mini App action is already registered. Action: '{action}'");
        }

        serviceCollection.AddSingleton(new MiniAppRoute(action, typeof(THandler)));
        return this;
    }

    public MiniAppBuilder UseMenuButton(string text, string? path = null)
    {
        serviceCollection.Replace(ServiceDescriptor.Singleton(new MiniAppMenuButton(text, path)));
        serviceCollection.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, MiniAppMenuButtonHostedService>());
        return this;
    }
}
