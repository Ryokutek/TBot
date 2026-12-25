using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestOptions.Stickers;

public class GetStickerSetOptions(string name) : BaseOptions
{
    [QueryParameter("name", Required = true)]
    public string Name { get; set; } = name;
}
