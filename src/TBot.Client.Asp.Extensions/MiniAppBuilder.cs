using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TBot.Client.Asp.Extensions.MiniApps.Hosting;
using TBot.Core.MiniApps;
using TBot.Core.MiniApps.Interfaces;
using TBot.Core.MiniApps.Streams;

namespace TBot.Client.Asp.Extensions;

public class MiniAppBuilder(IServiceCollection serviceCollection)
{
    public MiniAppBuilder AddAction<THandler>(string action) where THandler : class, IMiniAppHandler
    {
        if (IsTaken<MiniAppRoute>(route => route.Action, action)) {
            throw new InvalidOperationException($"Mini App action is already registered. Action: '{action}'");
        }

        serviceCollection.AddSingleton(new MiniAppRoute(action, typeof(THandler)));
        return this;
    }

    public MiniAppBuilder AddStream<THandler>(string stream) where THandler : class, IMiniAppStreamHandler
    {
        if (IsTaken<MiniAppStreamRoute>(route => route.Stream, stream)) {
            throw new InvalidOperationException($"Mini App stream is already registered. Stream: '{stream}'");
        }

        serviceCollection.AddSingleton(new MiniAppStreamRoute(stream, typeof(THandler)));
        return this;
    }

    public MiniAppBuilder UseMenuButton(string text, string? path = null)
    {
        serviceCollection.Replace(ServiceDescriptor.Singleton(new MiniAppMenuButton(text, path)));
        serviceCollection.TryAddEnumerable(ServiceDescriptor.Singleton<IHostedService, MiniAppMenuButtonHostedService>());
        return this;
    }

    private bool IsTaken<TRoute>(Func<TRoute, string> selectName, string name) where TRoute : class
    {
        return serviceCollection
            .Where(descriptor => !descriptor.IsKeyedService)
            .Select(descriptor => descriptor.ImplementationInstance)
            .OfType<TRoute>()
            .Any(route => string.Equals(selectName(route), name, StringComparison.Ordinal));
    }
}
