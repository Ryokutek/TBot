using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using TBot.Dto.Types;

namespace TBot.Core.RequestOptions.Reply;

public abstract class ReplyParameters(int messageId)
{
    [JsonProperty("message_id")]
    public int MessageId { get; set; } = messageId;

    [JsonProperty("chat_id", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(ChatIdentifierConverter))]
    public ChatIdentifier? ChatId { get; set; }
    
    [JsonProperty("allow_sending_without_reply", NullValueHandling = NullValueHandling.Ignore)]
    public bool? AllowSendingWithoutReply { get; set; }

    [JsonProperty("quote", NullValueHandling = NullValueHandling.Ignore)]
    public string? Quote { get; set; }
    
    [JsonProperty("quote_parse_mode", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(StringEnumConverter))]
    public ParseMode? QuoteParseMode { get; set; }
    
    [JsonProperty("quote_entities", NullValueHandling = NullValueHandling.Ignore)]
    public List<MessageEntityDto>? MessageEntities { get; set; }
    
    [JsonProperty("quote_position", NullValueHandling = NullValueHandling.Ignore)]
    public int? QuotePosition { get; set; }
}