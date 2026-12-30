using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TBot.Client.Asp.Extensions.MiniApps.Endpoints;
using TBot.Core.ConfigureOptions;

namespace TBot.Client.Asp.Extensions;

// ReSharper disable once InconsistentNaming
public class TBotMiniAppRouteBuilder(IEndpointRouteBuilder endpointRouteBuilder)
{
    public IEndpointConventionBuilder WithMiniAppEngine()
    {
        var options = endpointRouteBuilder.ServiceProvider.GetRequiredService<IOptions<MiniAppOptions>>().Value;
        var group = endpointRouteBuilder.MapGroup(options.ApiPath);

        group.MapGet(MiniAppClientScript.FileName, (RequestDelegate)MiniAppClientScript.HandleAsync);
        group.MapPost($"{{{MiniAppActionEndpoint.ActionParameter}}}", (RequestDelegate)MiniAppActionEndpoint.HandleAsync)
            .WithMetadata(new RequestSizeLimitAttribute(options.MaxPayloadBytes))
            .RequireMiniApp();
        group.MapPost(
                $"{MiniAppStreamEndpoint.PathPrefix}/{{{MiniAppStreamEndpoint.StreamParameter}}}",
                (RequestDelegate)MiniAppStreamEndpoint.HandleAsync)
            .WithMetadata(new RequestSizeLimitAttribute(options.MaxPayloadBytes))
            .DisableRequestTimeout()
            .RequireMiniApp();

        return group;
    }
}
