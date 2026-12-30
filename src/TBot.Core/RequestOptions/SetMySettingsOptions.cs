using TBot.Core.RequestOptions.Structure;

namespace TBot.Core.RequestOptions;

public class SetMySettingsOptions : BaseOptions
{
    [QueryParameter("supports_inline_queries", SendDefault = true)]
    public bool? SupportsInlineQueries { get; set; }

    [QueryParameter("inline_query_placeholder")]
    public string? InlineQueryPlaceholder { get; set; }

    [QueryParameter("needs_inline_query_location", SendDefault = true)]
    public bool? NeedsInlineQueryLocation { get; set; }

    [QueryParameter("inline_feedback_share_denominator", SendDefault = true)]
    public int? InlineFeedbackShareDenominator { get; set; }

    [QueryParameter("can_join_groups", SendDefault = true)]
    public bool? CanJoinGroups { get; set; }

    [QueryParameter("can_read_all_group_messages", SendDefault = true)]
    public bool? CanReadAllGroupMessages { get; set; }

    [QueryParameter("can_connect_to_business", SendDefault = true)]
    public bool? CanConnectToBusiness { get; set; }

    [QueryParameter("can_manage_bots", SendDefault = true)]
    public bool? CanManageBots { get; set; }

    [QueryParameter("supports_guest_queries", SendDefault = true)]
    public bool? SupportsGuestQueries { get; set; }

    [QueryParameter("supports_join_request_queries", SendDefault = true)]
    public bool? SupportsJoinRequestQueries { get; set; }

    [QueryParameter("has_topics_enabled", SendDefault = true)]
    public bool? HasTopicsEnabled { get; set; }

    [QueryParameter("allows_users_to_create_topics", SendDefault = true)]
    public bool? AllowsUsersToCreateTopics { get; set; }

    [QueryParameter("has_topic_sidebar", SendDefault = true)]
    public bool? HasTopicSidebar { get; set; }

    [QueryParameter("can_communicate_with_bots", SendDefault = true)]
    public bool? CanCommunicateWithBots { get; set; }

    [QueryParameter("callback_query_mode")]
    public string? CallbackQueryMode { get; set; }
}
