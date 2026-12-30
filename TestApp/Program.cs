using TBot.Client.Asp.Extensions;
using TBot.Core.MiniApps;
using TestApp;
using TestApp.InlineMode;
using TestApp.MiniApp;

var builder = WebApplication.CreateBuilder(args);

builder.AddTBot(bot =>
{
    bot.AddLongPolling()
        .AddUpdateEngine()
        .AddTrigger<WelcomeTrigger>()
        .AddCommand<InlineSetupHandler>("inline")
        .AddInlineQuery<InlineGreetingHandler>()
        .AddChosenInlineResult<InlineGreetingSentHandler>(InlineGreetingHandler.Route);

    bot.AddMiniApp()
        .AddAction<GreetHandler>("greet")
        .AddStream<CounterHandler>("counter");
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.RunTBot().WithUpdateEngine();
app.UseTBotMiniApp().WithMiniAppEngine();
app.MapGet("/me", (MiniAppContext miniApp) => miniApp.User).RequireMiniApp();

await app.RunAsync();
