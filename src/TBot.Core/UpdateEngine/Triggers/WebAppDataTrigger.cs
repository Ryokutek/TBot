namespace TBot.Core.UpdateEngine.Triggers;

public class WebAppDataTrigger<THandler>(string? buttonText = null) : SyncUpdateTrigger<THandler>
{
    public string? ButtonText { get; } = buttonText;

    protected override bool Check(UpdateContext context)
    {
        var webAppData = context.UpdateDto.Message?.WebAppData;
        if (webAppData is null) {
            return false;
        }

        return ButtonText is null || string.Equals(webAppData.ButtonText, ButtonText, StringComparison.Ordinal);
    }
}
