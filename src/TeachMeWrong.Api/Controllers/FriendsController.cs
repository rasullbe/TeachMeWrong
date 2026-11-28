using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Features.Friends.GetPendingRequests;
using TeachMeWrong.Api.Features.Friends.GetSentRequests;
using TeachMeWrong.Api.Features.Friends.ListFriends;
using TeachMeWrong.Api.Features.Friends.RemoveFriend;
using TeachMeWrong.Api.Features.Friends.RespondFriendRequest;
using TeachMeWrong.Api.Features.Friends.SendFriendRequest;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class FriendsController : ApiControllerBase
{
    public FriendsController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [HttpGet]
    public Task<ActionResult<ApiResponse<IReadOnlyList<FriendDto>>>> List(CancellationToken cancellationToken) =>
        ExecuteAsync(new ListFriendsQuery(), cancellationToken);

    [HttpGet("requests/sent")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<FriendRequestDto>>>> Sent(CancellationToken cancellationToken) =>
        ExecuteAsync(new GetSentRequestsQuery(), cancellationToken);

    [HttpGet("requests/pending")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<FriendRequestDto>>>> Pending(CancellationToken cancellationToken) =>
        ExecuteAsync(new GetPendingRequestsQuery(), cancellationToken);

    [HttpPost("requests")]
    public Task<ActionResult<ApiResponse<FriendRequestDto>>> Send(
        [FromBody] SendFriendRequestDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new SendFriendRequestCommand(dto), cancellationToken, "Friend request sent.");

    [HttpPost("requests/{friendshipId:long}/accept")]
    public Task<ActionResult<ApiResponse<FriendDto>>> Accept(
        long friendshipId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new RespondFriendRequestCommand(friendshipId, true), cancellationToken, "Friend request accepted.");

    [HttpPost("requests/{friendshipId:long}/decline")]
    public Task<ActionResult<ApiResponse<FriendDto>>> Decline(
        long friendshipId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new RespondFriendRequestCommand(friendshipId, false), cancellationToken, "Friend request declined.");

    [HttpDelete("{friendshipId:long}")]
    public Task<ActionResult<ApiResponse<string>>> Remove(
        long friendshipId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new RemoveFriendCommand(friendshipId), cancellationToken, "Friendship removed.");
}
