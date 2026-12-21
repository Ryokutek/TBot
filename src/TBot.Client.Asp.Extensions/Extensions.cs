using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using TBot.Client.Asp.Extensions.MiniApps.Access;

namespace TBot.Client.Asp.Extensions;

public static class Extensions
{
    extension(WebApplicationBuilder applicationBuilder)
    {
        public IServiceCollection AddTBot()
        {
            _ = new TBotBuilder(applicationBuilder);
            return applicationBuilder.Services;
        }

        public IServiceCollection AddTBot(Action<TBotBuilder> option)
        {
            option(new TBotBuilder(applicationBuilder));
            return applicationBuilder.Services;
        }
    }

    public static TBotLongPollingBuilder RunTBot(this IApplicationBuilder applicationBuilder)
    {
        return new TBotLongPollingBuilder(applicationBuilder.ApplicationServices);
    }
    
    public static TBotRouteBuilder UseTBotRoute(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        return new TBotRouteBuilder(endpointRouteBuilder);
    }

    public static TBotMiniAppRouteBuilder UseTBotMiniApp(this IEndpointRouteBuilder endpointRouteBuilder)
    {
        return new TBotMiniAppRouteBuilder(endpointRouteBuilder);
    }

    public static TBuilder RequireMiniApp<TBuilder>(this TBuilder builder) where TBuilder : IEndpointConventionBuilder
    {
        builder.Finally(endpoint =>
        {
            var next = endpoint.RequestDelegate
                       ?? throw new InvalidOperationException($"Endpoint has no request delegate: {endpoint.DisplayName}");
            endpoint.RequestDelegate = MiniAppGate.Protect(next);
        });
        return builder;
    }
}