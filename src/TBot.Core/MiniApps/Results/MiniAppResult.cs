namespace TBot.Core.MiniApps.Results;

public sealed class MiniAppResult
{
    private MiniAppResult(int statusCode, object? value, string? error, string? description)
    {
        StatusCode = statusCode;
        Value = value;
        Error = error;
        Description = description;
    }

    public int StatusCode { get; }
    public object? Value { get; }
    public string? Error { get; }
    public string? Description { get; }
    public bool IsOk => Error is null;

    public static MiniAppResult Ok(object? value = null)
    {
        return new MiniAppResult(200, value, null, null);
    }

    public static MiniAppResult Fail(string error, string? description = null, int statusCode = 400)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(error);
        ArgumentOutOfRangeException.ThrowIfLessThan(statusCode, 400);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(statusCode, 599);
        return new MiniAppResult(statusCode, null, error, description);
    }
}
