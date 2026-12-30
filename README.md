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

### Streams

A stream keeps one request open and sends events to the app as they happen. It is registered next to the actions and receives the same verified user.

```csharp
bot.AddMiniApp()
    .AddAction<ProfileHandler>("profile")
    .AddStream<RoomHandler>("room");
```

```csharp
public class RoomHandler(IRooms rooms) : MiniAppStreamHandlerBase<RoomRequest>
{
    protected override async Task<MiniAppStreamResult> HandleAsync(RoomRequest request, CancellationToken cancellationToken)
    {
        if (!await rooms.IsMemberAsync(request.RoomId, UserId, cancellationToken)) {
            return Fail("not_a_member", "Join the room first", 403);
        }

        return Open(WatchAsync(request.RoomId, cancellationToken));
    }

    private async IAsyncEnumerable<MiniAppStreamEvent> WatchAsync(
        int roomId,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await foreach (var change in rooms.WatchAsync(roomId, cancellationToken)) {
            yield return new MiniAppStreamEvent("changed", change);
        }
    }
}
```

`Fail` sends the same JSON error as an action, before the stream starts. Use `MiniAppStreamHandlerBase` without a type argument when the stream has no request body.

The cancellation token fires when the client disconnects and when the host starts to shut down. A stream handler must pass it to everything it waits for. A stream that ignores the token:

- holds up the shutdown;
- outlives its client: the enumeration and its scope stay alive until the next event, or forever if none comes.

The handler and its scoped services live as long as the stream, so do not keep a database connection in them.

```js
import { stream, MiniAppError } from '/tbot/miniapp/client.js';

const leaving = new AbortController();

for await (const { name, data } of stream('room', { roomId: 7 }, { signal: leaving.signal })) {
    show(name, data);
}
```

| How the loop ends | Meaning |
| --- | --- |
| It finishes, `signal` is aborted | The app left the stream |
| It finishes, `signal` is not aborted | The handler has no more events, see below |
| `MiniAppError` with `error: 'stream_lost'` and `status: 0` | The connection broke, the handler failed, the host stopped, or nothing arrived for 35 seconds |
| `MiniAppError` with any other `error` | The server refused the stream |

The client does not reconnect. The application opens the stream again after `stream_lost`, with a growing pause between the attempts. Events sent in between are not repeated, so let the handler send the current state as its first event.

The protocol has no closing event. A proxy that turns a cut connection into a normal end looks the same as a handler that has finished, so an application whose stream should never end opens it again after a normal end as well.

Without the client, send `POST {ApiPath}/stream/{name}` with the same header and body as for an action. The response is `text/event-stream`, the data of every event is JSON:

```
event: changed
data: {"roomId":7,"players":3}

: heartbeat

```

The heartbeat goes out every `StreamHeartbeat`, 30 seconds at most, so that proxies keep the connection open. A proxy in front of the application must not buffer the response.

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
    "MaxPayloadBytes": 262144,
    "StreamHeartbeat": "00:00:15"
  }
}
```

### Security notes

- `StartParam` is chosen by whoever created the link. Check access to anything it points to, for example group membership.
- Data received through `AddWebAppData` can be forged by the client.
- Init data can be reused until `InitDataLifetime` expires, so make actions safe to repeat.
- Init data is checked only when a stream opens, so an open stream outlives `InitDataLifetime`.
- The library does not limit the number of streams per user, and every stream holds its own service scope. Cap them in the handler, and keep any queue behind a stream bounded.

## Inline mode

A user types the bot username in any chat and picks a result, and the message is sent on behalf of the user.

```csharp
bot.AddLongPolling()
    .AddUpdateEngine()
    .AddInlineQuery<SearchHandler>()
    .AddChosenInlineResult<TableSentHandler>("table");
```

`AddInlineQuery` handles every inline query. `AddChosenInlineResult` matches the id of the chosen result the way `AddCallback` matches callback data: the route `table` receives `table` and `table:42`.

```csharp
public class SearchHandler(ITBotClient client) : UpdateHandlerBase
{
    protected override async Task HandleAsync(CancellationToken cancellationToken)
    {
        var table = new InlineQueryResultArticle("table:42", "Open a table", new InputTextMessageContent("The table is opening"))
        {
            Description = "Everybody in the chat can join",
            ReplyMarkup = TableKeyboard.Create()
        };

        await client.AnswerInlineQueryAsync(
            new AnswerInlineQueryOptions(UpdateDto.InlineQuery!.Id, [table]) { CacheTime = 0, IsPersonal = true },
            cancellationToken);
    }
}
```

```csharp
public static class TableKeyboard
{
    public static InlineKeyboardMarkup Create()
    {
        var keyboard = new InlineKeyboardMarkup();
        keyboard.Add(new InlineKeyboardButton { Text = "Join", Url = "https://t.me/example_bot?startapp=table" });
        return keyboard;
    }
}
```

```csharp
public class TableSentHandler(ITBotClient client) : UpdateHandlerBase
{
    protected override async Task HandleAsync(CancellationToken cancellationToken)
    {
        if (UpdateDto.ChosenInlineResult?.InlineMessageId is { } messageId) {
            await client.EditInlineMessageTextAsync(
                new EditInlineMessageTextOptions(messageId, "The table is open") { ReplyMarkup = TableKeyboard.Create() },
                cancellationToken);
        }
    }
}
```

- Telegram caches an answer for 300 seconds unless `CacheTime` is set. `CacheTime = 0` turns the cache off.
- `InlineMessageId` is present only when the result has an inline keyboard. An edit without `ReplyMarkup` removes the keyboard.
- Neither update names the chat, so `ChatId` in a handler is the id of the user. `InlineQuery.ChatType` tells only the type of the chat.
- When `AllowedUpdates` is set, it must contain `inline_query` and `chosen_inline_result`.

### Turning inline mode on

Telegram sends inline queries only to bots with inline mode turned on, and chosen results only to bots with inline feedback. Set both from the bot, or in @BotFather:

```csharp
await client.SetMySettingsAsync(new SetMySettingsOptions
{
    SupportsInlineQueries = true,
    InlineQueryPlaceholder = "Pick a table",
    InlineFeedbackShareDenominator = 1
});
```

`InlineFeedbackShareDenominator = 1` delivers every chosen result, `0` delivers none. A property that is not set leaves the setting unchanged.
