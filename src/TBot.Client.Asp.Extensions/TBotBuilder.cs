using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using TBot.Client.Asp.Extensions.MiniApps.Access;
using TBot.Client.Asp.Extensions.MiniApps.Configuration;
using TBot.Client.Services.CallLimiter;
using TBot.Client.Services.HttpRequests;
using TBot.Client.Services.LongPolling;
using TBot.Client.Services.MiniApps;
using TBot.Client.Services.Stores;
using TBot.Client.Services.UpdateEngine;
using TBot.Core.CallLimiter.Interfaces;
using TBot.Core.ConfigureOptions;
using TBot.Core.LongPolling.Interfaces;
using TBot.Core.MiniApps.Interfaces;
using TBot.Core.RequestManagement.Interfaces;
using TBot.Core.TBot.Interfaces;
using TBot.Core.UpdateEngine;
using TBot.Core.UpdateEngine.Interfaces;

namespace TBot.Client.Asp.Extensions;

// ReSharper disable once InconsistentNaming
public class TBotBuilder
{
    private readonly IServiceCollection _serviceCollection;
    private readonly IConfiguration _configuration;

    public TBotBuilder(WebApplicationBuilder webApplicationBuilder)
    {
        _serviceCollection = webApplicationBuilder.Services;
        _configuration = webApplicationBuilder.Configuration;

        ConfigureOptions();
        
        _serviceCollection
            .AddHttpClient<IRequestService, TBotRequestService>().Services
            .AddTransient<ITBotClient, TBotClient>()
            .AddSingleton<BotIdentity>();
    }

    public TBotBuilder EnableCallLimiter()
    {
        _serviceCollection.TryAddSingleton(TimeProvider.System);
        _serviceCollection.TryAddSingleton<ITBotStore, MemoryStore>();
        _serviceCollection.AddSingleton<ICallLimiterService, CallLimiterService>();
        return this;
    }
    
    public TBotBuilder AddLongPolling()
    {
        _serviceCollection.AddSingleton<ILongPollingService, LongPollingService>();
        return this;
    }
    
    public UpdateEngineBuilder AddUpdateEngine()
    {
        _serviceCollection.AddScoped<IUpdateEngineService, UpdateEngineService>();
        return new UpdateEngineBuilder(_serviceCollection);
    }

    public MiniAppBuilder AddMiniApp(Action<MiniAppOptions>? configure = null)
    {
        var optionsBuilder = _serviceCollection
            .AddOptions<MiniAppOptions>()
            .Bind(_configuration.GetSection($"{TBotOptions.OptionsName}:{MiniAppOptions.OptionsName}"));
        if (configure is not null) {
            optionsBuilder.Configure(configure);
        }

        optionsBuilder.ValidateOnStart();
        _serviceCollection.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<MiniAppOptions>, MiniAppOptionsValidator>());

        _serviceCollection.TryAddSingleton(TimeProvider.System);
        _serviceCollection.TryAddSingleton<IMiniAppInitDataVerifier, MiniAppInitDataVerifier>();
        _serviceCollection.TryAddSingleton<IMiniAppLauncher, MiniAppLauncher>();
        _serviceCollection.TryAddScoped<IMiniAppEngineService, MiniAppEngineService>();
        _serviceCollection.TryAddScoped<IMiniAppStreamEngineService, MiniAppStreamEngineService>();
        _serviceCollection.TryAddScoped<MiniAppContextHolder>();
        _serviceCollection.TryAddScoped(services => services.GetRequiredService<MiniAppContextHolder>().Context);

        return new MiniAppBuilder(_serviceCollection);
    }

    private void ConfigureOptions()
    {
        _serviceCollection.AddOptions<TBotOptions>(_configuration, TBotOptions.OptionsName);
        _serviceCollection.AddOptions<CallLimiterOptions>(_configuration, $"{TBotOptions.OptionsName}:{CallLimiterOptions.OptionsName}");
        _serviceCollection.AddOptions<UpdateOptions>(_configuration, $"{TBotOptions.OptionsName}:{UpdateOptions.OptionsName}");
    }
}