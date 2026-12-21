using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TBot.Core.ConfigureOptions;
using TBot.Core.MiniApps.InitData;
using TBot.Core.MiniApps.Interfaces;
using TBot.Dto.MiniApps;

namespace TBot.Client.Services.MiniApps;

public sealed class MiniAppInitDataVerifier(
    IOptions<TBotOptions> botOptions,
    IOptions<MiniAppOptions> miniAppOptions,
    TimeProvider timeProvider) : IMiniAppInitDataVerifier
{
    private const string HashField = "hash";
    private const string AuthDateField = "auth_date";
    private const string UserField = "user";

    private static readonly TimeSpan ClockSkew = TimeSpan.FromMinutes(5);

    private readonly byte[] _secretKey = HMACSHA256.HashData(
        "WebAppData"u8,
        Encoding.UTF8.GetBytes(botOptions.Value.Token));

    public MiniAppVerification Verify(string? rawInitData)
    {
        if (string.IsNullOrWhiteSpace(rawInitData)) {
            return MiniAppVerification.Rejected(MiniAppInitDataStatus.Missing);
        }

        var fields = ParseFields(rawInitData);
        if (fields is null || !fields.Remove(HashField, out var hash)) {
            return MiniAppVerification.Rejected(MiniAppInitDataStatus.Malformed);
        }

        if (!HasValidSignature(fields, hash)) {
            return MiniAppVerification.Rejected(MiniAppInitDataStatus.InvalidSignature);
        }

        if (!TryReadAuthDate(fields, out var authDate)) {
            return MiniAppVerification.Rejected(MiniAppInitDataStatus.Malformed);
        }

        var age = timeProvider.GetUtcNow() - authDate;
        if (age > miniAppOptions.Value.InitDataLifetime || age < -ClockSkew) {
            return MiniAppVerification.Rejected(MiniAppInitDataStatus.Expired);
        }

        var initData = ReadInitData(fields, authDate);
        return initData is null
            ? MiniAppVerification.Rejected(MiniAppInitDataStatus.Malformed)
            : MiniAppVerification.Valid(initData);
    }

    private static SortedDictionary<string, string>? ParseFields(string rawInitData)
    {
        var fields = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var pair in rawInitData.Split('&')) {
            var separator = pair.IndexOf('=');
            if (separator <= 0) {
                return null;
            }

            if (!fields.TryAdd(Decode(pair[..separator]), Decode(pair[(separator + 1)..]))) {
                return null;
            }
        }

        return fields;
    }

    private static string Decode(string value)
    {
        return Uri.UnescapeDataString(value.Replace('+', ' '));
    }

    private bool HasValidSignature(SortedDictionary<string, string> fields, string hash)
    {
        Span<byte> received = stackalloc byte[HMACSHA256.HashSizeInBytes];
        if (hash.Length != received.Length * 2
            || Convert.FromHexString(hash, received, out _, out _) != System.Buffers.OperationStatus.Done) {
            return false;
        }

        var checkString = string.Join('\n', fields.Select(field => $"{field.Key}={field.Value}"));
        var expected = HMACSHA256.HashData(_secretKey, Encoding.UTF8.GetBytes(checkString));
        return CryptographicOperations.FixedTimeEquals(expected, received);
    }

    private static bool TryReadAuthDate(SortedDictionary<string, string> fields, out DateTimeOffset authDate)
    {
        authDate = default;
        if (!fields.TryGetValue(AuthDateField, out var value)
            || !long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
            || seconds > DateTimeOffset.MaxValue.ToUnixTimeSeconds()) {
            return false;
        }

        authDate = DateTimeOffset.FromUnixTimeSeconds(seconds);
        return true;
    }

    private static MiniAppInitData? ReadInitData(SortedDictionary<string, string> fields, DateTimeOffset authDate)
    {
        try {
            var user = ReadJson<MiniAppUserDto>(fields, UserField);
            if (user is null || user.Id == 0) {
                return null;
            }

            return new MiniAppInitData
            {
                User = user,
                AuthDate = authDate,
                Receiver = ReadJson<MiniAppUserDto>(fields, "receiver"),
                Chat = ReadJson<MiniAppChatDto>(fields, "chat"),
                ChatType = fields.GetValueOrDefault("chat_type"),
                ChatInstance = fields.GetValueOrDefault("chat_instance"),
                StartParam = fields.GetValueOrDefault("start_param"),
                QueryId = fields.GetValueOrDefault("query_id"),
                ChatJoinRequestQueryId = fields.GetValueOrDefault("chat_join_request_query_id"),
                CanSendAfterSeconds = ReadInt(fields, "can_send_after")
            };
        }
        catch (JsonException) {
            return null;
        }
    }

    private static T? ReadJson<T>(SortedDictionary<string, string> fields, string name) where T : class
    {
        return fields.TryGetValue(name, out var json) ? JsonSerializer.Deserialize<T>(json) : null;
    }

    private static int? ReadInt(SortedDictionary<string, string> fields, string name)
    {
        return int.TryParse(fields.GetValueOrDefault(name), NumberStyles.None, CultureInfo.InvariantCulture, out var value)
            ? value
            : null;
    }
}
