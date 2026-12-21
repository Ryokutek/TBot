using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using TBot.Core.ConfigureOptions;
using TBot.Core.MiniApps.Interfaces;
using TBot.Core.MiniApps.Launch;
using TBot.Core.RequestOptions.Menu;
using TBot.Core.RequestOptions.Reply.MarkumParameters.Buttons;
using TBot.Core.RequestOptions.WebApps;
using TBot.Core.UpdateEngine;

namespace TBot.Client.Services.MiniApps;

public sealed partial class MiniAppLauncher(IOptions<MiniAppOptions> options, BotIdentity botIdentity) : IMiniAppLauncher
{
    private const string TelegramUrl = "https://t.me";

    public string Page(string? path = null)
    {
        var url = options.Value.Url;
        if (string.IsNullOrWhiteSpace(url)) {
            throw new InvalidOperationException(
                $"Mini App url is not configured. Set {TBotOptions.OptionsName}:{MiniAppOptions.OptionsName}:{nameof(MiniAppOptions.Url)}");
        }

        return string.IsNullOrEmpty(path) ? url : $"{url.TrimEnd('/')}/{path.TrimStart('/')}";
    }

    public string Link(string? startParam = null, MiniAppMode mode = MiniAppMode.Default)
    {
        var username = botIdentity.Username
                       ?? throw new InvalidOperationException($"Bot username is unknown. Call {nameof(BotIdentity)}.{nameof(BotIdentity.SetUsername)} first");

        if (startParam is not null && !StartParamRegex().IsMatch(startParam)) {
            throw new ArgumentException(
                "Start parameter must be 1-64 characters long and contain only latin letters, digits, '_' and '-'", nameof(startParam));
        }

        var shortName = options.Value.ShortName;
        var hasShortName = !string.IsNullOrWhiteSpace(shortName);
        var query = new List<string>();

        if (startParam is not null) {
            query.Add($"startapp={startParam}");
        }
        else if (!hasShortName) {
            query.Add("startapp");
        }

        if (mode != MiniAppMode.Default) {
            query.Add($"mode={mode.ToString().ToLowerInvariant()}");
        }

        var address = hasShortName ? $"{TelegramUrl}/{username}/{shortName}" : $"{TelegramUrl}/{username}";
        return query.Count == 0 ? address : $"{address}?{string.Join('&', query)}";
    }

    public InlineKeyboardButton Button(string text, string? path = null)
    {
        return new InlineKeyboardButton { Text = text, WebApp = new WebAppInfo(Page(path)) };
    }

    public InlineKeyboardButton LinkButton(string text, string? startParam = null, MiniAppMode mode = MiniAppMode.Default)
    {
        return new InlineKeyboardButton { Text = text, Url = Link(startParam, mode) };
    }

    public KeyboardButton ReplyButton(string text, string? path = null)
    {
        return new KeyboardButton { Text = text, WebApp = new WebAppInfo(Page(path)) };
    }

    public MenuButton MenuButton(string text, string? path = null)
    {
        return Core.RequestOptions.Menu.MenuButton.WebApp(text, Page(path));
    }

    [GeneratedRegex(@"\A[a-zA-Z0-9_-]{1,64}\z")]
    private static partial Regex StartParamRegex();
}
