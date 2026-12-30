namespace TBot.Core.MiniApps.Results;

public static class MiniAppErrors
{
    public const string InitDataMissing = "init_data_missing";
    public const string InitDataMalformed = "init_data_malformed";
    public const string InitDataInvalid = "init_data_invalid";
    public const string InitDataExpired = "init_data_expired";
    public const string UnknownAction = "unknown_action";
    public const string UnknownStream = "unknown_stream";
    public const string InvalidPayload = "invalid_payload";
    public const string PayloadTooLarge = "payload_too_large";
    public const string Internal = "internal_error";
}
