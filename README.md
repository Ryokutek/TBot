# TBot
The library for developing a Telegram bot.

## Call limits

`EnableCallLimiter()` keeps the bot inside the Telegram limits: requests per second for the whole bot and messages per minute for every group. A request rejected with 429 is sent again after the time Telegram asks for.

The counters live in `ITBotStore`. The default store keeps them in memory; register your own implementation to share them between instances.

```csharp
builder.AddTBot(bot => bot.EnableCallLimiter());
```

```json
"TBotOptions": {
  "CallLimiterOptions": {
    "MaxRequestsPerSecond": 25,
    "MaxCalls": 20,
    "CallsInterval": "00:01:00",
    "MaxRetries": 3,
    "MaxRetryAfter": "00:00:30"
  }
}
```

## Mini Apps

A Mini App action works like a bot command: a name is mapped to a handler, and the handler receives a verified user.

### Backend

```csharp
builder.AddTBot(bot =>
{
    bot.AddLongPolling()
        .AddUpdateEngine()
        .AddCommand<StartHandler>("start");

    bot.AddMiniApp()
        .AddAction<ProfileHandler>("profile")
        .AddAction<RenameHandler>("rename")
        .UseMenuButton("Open");
});

var app = builder.Build();

app.RunTBot().WithUpdateEngine();
app.UseTBotMiniApp().WithMiniAppEngine();
```

```csharp
public class RenameHandler(IProfiles profiles) : MiniAppHandlerBase<RenameRequest>
{
    protected override async Task<MiniAppResult> HandleAsync(RenameRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) {
            return Fail("name_required", "Name cannot be empty");
        }

        return Ok(await profiles.RenameAsync(UserId, request.Name, cancellationToken));
    }
}
```

Use `MiniAppHandlerBase` without a type argument when the action has no request body. `UserId`, `User`, `StartParam` and `InitData` are available in every handler. `MiniAppContext` can be injected into any scoped service.

### Frontend

The library serves a small client that attaches the init data to every call:

```html
<script src="https://telegram.org/js/telegram-web-app.js"></script>
<script type="module">
    import { call } from '/tbot/miniapp/client.js';

    const profile = await call('rename', { name: 'Rem' });
</script>
```

A failed call throws `MiniAppError` with `error`, `message` and `status`. Without the client, send `POST {ApiPath}/{action}` with a JSON body and the `Authorization: MiniApp <Telegram.WebApp.initData>` header. The response is `{ "ok": true, "result": ... }` or `{ "ok": false, "error": "...", "description": "..." }`.

If the frontend is hosted on another origin, configure CORS as usual: `app.UseTBotMiniApp().WithMiniAppEngine().RequireCors("frontend")`.

### Regular endpoints

```csharp
app.MapGroup("/api").RequireMiniApp()
    .MapGet("/me", (MiniAppContext miniApp) => miniApp.User);
```

Init data is verified before the request body is read.

### Opening the app

Inject `IMiniAppLauncher`:

| Method | Where it works |
| --- | --- |
| `Button(text, path)` | Inline keyboard, private chats only |
| `LinkButton(text, startParam, mode)` | Inline keyboard, any chat including groups |
| `ReplyButton(text, path)` | Reply keyboard, private chats only, see below |
| `MenuButton(text, path)` | For `SetChatMenuButtonAsync` |

`Link` and `LinkButton` need the bot username: call `BotIdentity.SetUsername` after `GetMeAsync`. They also need a Main Mini App, or a direct link app whose `ShortName` is set, both created in @BotFather.

An app opened with `ReplyButton` gets empty init data, so actions reject it. It returns data with `Telegram.WebApp.sendData`, which is handled by `AddUpdateEngine().AddWebAppData<THandler>("Button text")`.

### Configuration

```json
"TBotOptions": {
  "MiniAppOptions": {
    "Url": "https://app.example.com",
    "ShortName": "app",
    "ApiPath": "/tbot/miniapp",
    "InitDataLifetime": "1.00:00:00",
    "MaxPayloadBytes": 262144
  }
}
```

### Security notes

- `StartParam` is chosen by whoever created the link. Check access to anything it points to, for example group membership.
- Data received through `AddWebAppData` can be forged by the client.
- Init data can be reused until `InitDataLifetime` expires, so make actions safe to repeat.
