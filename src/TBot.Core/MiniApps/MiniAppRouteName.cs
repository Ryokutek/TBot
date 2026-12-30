using System.Text.RegularExpressions;

namespace TBot.Core.MiniApps;

internal static partial class MiniAppRouteName
{
    public static bool IsValid(string name)
    {
        return NameRegex().IsMatch(name);
    }

    [GeneratedRegex(@"\A[a-zA-Z0-9][a-zA-Z0-9._-]*\z")]
    private static partial Regex NameRegex();
}
