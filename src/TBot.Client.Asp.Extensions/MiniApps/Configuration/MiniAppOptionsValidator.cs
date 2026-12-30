using Microsoft.Extensions.Options;
using TBot.Core.ConfigureOptions;

namespace TBot.Client.Asp.Extensions.MiniApps.Configuration;

internal sealed class MiniAppOptionsValidator : IValidateOptions<MiniAppOptions>
{
    private static readonly TimeSpan MaxStreamHeartbeat = TimeSpan.FromSeconds(30);

    public ValidateOptionsResult Validate(string? name, MiniAppOptions options)
    {
        var failures = new List<string>();

        if (!string.IsNullOrWhiteSpace(options.Url) && !IsHttps(options.Url)) {
            failures.Add($"{nameof(MiniAppOptions.Url)} must be an absolute https url");
        }

        if (string.IsNullOrWhiteSpace(options.ApiPath) || !options.ApiPath.StartsWith('/')) {
            failures.Add($"{nameof(MiniAppOptions.ApiPath)} must start with '/'");
        }

        if (options.InitDataLifetime <= TimeSpan.Zero) {
            failures.Add($"{nameof(MiniAppOptions.InitDataLifetime)} must be positive");
        }

        if (options.MaxPayloadBytes <= 0) {
            failures.Add($"{nameof(MiniAppOptions.MaxPayloadBytes)} must be positive");
        }

        if (options.StreamHeartbeat <= TimeSpan.Zero || options.StreamHeartbeat > MaxStreamHeartbeat) {
            failures.Add($"{nameof(MiniAppOptions.StreamHeartbeat)} must be positive and not longer than {MaxStreamHeartbeat.TotalSeconds} seconds");
        }

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    private static bool IsHttps(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps;
    }
}
