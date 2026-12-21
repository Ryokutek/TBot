using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestOptions.Menu;

public class GetChatMenuButtonOptions : BaseOptions
{
    [QueryParameter("chat_id")]
    public long? ChatId { get; set; }
}
