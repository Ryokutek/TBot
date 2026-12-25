using System.Net;
using TBot.Dto.Responses;

namespace TBot.Core.Responses;

public static class ResponseExtensions
{
    private static readonly string[] MissingChatMarkers = ["chat not found", "PEER_ID_INVALID"];
    private static readonly string[] MissingMemberMarkers = ["user not found", "PARTICIPANT_ID_INVALID", "USER_ID_INVALID"];
    private static readonly string[] RejectedFileMarkers = ["file"];

    public static bool IsBadRequest<TResultDto>(this ResponseDto<TResultDto> response)
    {
        return response.ErrorCode == (int)HttpStatusCode.BadRequest;
    }

    public static bool IsChatUnavailable<TResultDto>(this ResponseDto<TResultDto> response)
    {
        return response.ErrorCode == (int)HttpStatusCode.Forbidden || response.IsBadRequestWith(MissingChatMarkers);
    }

    public static bool IsMemberMissing<TResultDto>(this ResponseDto<TResultDto> response)
    {
        return response.IsBadRequestWith(MissingMemberMarkers);
    }

    public static bool IsFileRejected<TResultDto>(this ResponseDto<TResultDto> response)
    {
        return response.IsBadRequestWith(RejectedFileMarkers);
    }

    private static bool IsBadRequestWith<TResultDto>(this ResponseDto<TResultDto> response, string[] markers)
    {
        return response.IsBadRequest()
            && response.Description is { } description
            && markers.Any(marker => description.Contains(marker, StringComparison.OrdinalIgnoreCase));
    }
}
