using System.Text.Json.Serialization;

namespace TBot.Dto.Types;

/// <summary>
/// This object contains information about one member of a chat. Currently, the following 6 types of chat members are supported:
/// owner ("creator"), administrator ("administrator"), member ("member"), restricted ("restricted"), left ("left") and banned ("kicked").
/// Only the fields shared by all of them are mapped here, plus is_member which is present for restricted members
/// and is_anonymous which is present for owners and administrators.
/// </summary>
public class ChatMemberDto
{
	public const string OwnerStatus = "creator";
	public const string AdministratorStatus = "administrator";
	public const string MemberStatus = "member";
	public const string RestrictedStatus = "restricted";
	public const string LeftStatus = "left";
	public const string BannedStatus = "kicked";

	/// <summary>
	/// The member's status in the chat
	/// </summary>
	[JsonPropertyName("status")]
	public string Status { get; set; } = null!;

	/// <summary>
	/// Information about the user
	/// </summary>
	[JsonPropertyName("user")]
	public UserDto User { get; set; } = null!;

	/// <summary>
	/// Optional. Restricted members only. True, if the user is a member of the chat at the moment of the request
	/// </summary>
	[JsonPropertyName("is_member")]
	public bool? IsMember { get; set; }

	/// <summary>
	/// Optional. Owners and administrators only. True, if the user's presence in the chat is hidden
	/// </summary>
	[JsonPropertyName("is_anonymous")]
	public bool? IsAnonymous { get; set; }

	/// <summary>
	/// True, if the user is currently in the chat: owner, administrator, member, or restricted member that has not left
	/// </summary>
	[JsonIgnore]
	public bool IsPresent => Status switch
	{
		OwnerStatus or AdministratorStatus or MemberStatus => true,
		RestrictedStatus => IsMember == true,
		_ => false
	};
}
