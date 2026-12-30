using Microsoft.Extensions.DependencyInjection;
using TBot.Core.UpdateEngine;
using TBot.Core.UpdateEngine.Interfaces;
using TBot.Core.UpdateEngine.Triggers;

namespace TBot.Client.Asp.Extensions;

public class UpdateEngineBuilder(IServiceCollection serviceCollection)
{
    public UpdateEngineBuilder AddTrigger<TTrigger>() where TTrigger : class, IUpdateTrigger
    {
        serviceCollection.AddScoped<IUpdateTrigger, TTrigger>();
        return this;
    }

    public UpdateEngineBuilder AddCommand<THandler>(string command) where THandler : class, IUpdateHandler
    {
        return AddTrigger<THandler>(new CommandTrigger<THandler>(command));
    }

    public UpdateEngineBuilder AddCallback<THandler>(string route) where THandler : class, IUpdateHandler
    {
        return AddTrigger<THandler>(new CallbackTrigger<THandler>(route));
    }

    public UpdateEngineBuilder AddText<THandler>(string text) where THandler : class, IUpdateHandler
    {
        return AddTrigger<THandler>(new TextTrigger<THandler>(text));
    }

    public UpdateEngineBuilder AddWebAppData<THandler>(string? buttonText = null) where THandler : class, IUpdateHandler
    {
        return AddTrigger<THandler>(new WebAppDataTrigger<THandler>(buttonText));
    }

    public UpdateEngineBuilder AddInlineQuery<THandler>() where THandler : class, IUpdateHandler
    {
        return AddTrigger<THandler>(new InlineQueryTrigger<THandler>());
    }

    public UpdateEngineBuilder AddChosenInlineResult<THandler>(string route) where THandler : class, IUpdateHandler
    {
        return AddTrigger<THandler>(new ChosenInlineResultTrigger<THandler>(route));
    }

    public UpdateEngineBuilder AddFallback<THandler>() where THandler : class, IUpdateHandler
    {
        serviceCollection.AddSingleton(new UpdateFallback(typeof(THandler)));
        return this;
    }

    private UpdateEngineBuilder AddTrigger<THandler>(IUpdateTrigger trigger) where THandler : class, IUpdateHandler
    {
        serviceCollection.AddSingleton(trigger);
        return this;
    }
}
