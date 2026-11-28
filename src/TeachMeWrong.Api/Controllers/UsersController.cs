using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Constants;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Features.Users.GetAllUsers;
using TeachMeWrong.Api.Features.Users.GetMySettings;
using TeachMeWrong.Api.Features.Users.GetUserById;
using TeachMeWrong.Api.Features.Users.SetUserActiveStatus;
using TeachMeWrong.Api.Features.Users.UpdateMySettings;
using TeachMeWrong.Api.Features.Users.UpdateUser;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class UsersController : ApiControllerBase
{
    public UsersController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [HttpGet("me/settings")]
    public Task<ActionResult<ApiResponse<UserSettingsDto>>> GetMySettings(CancellationToken cancellationToken) =>
        ExecuteAsync(new GetMySettingsQuery(), cancellationToken);

    [HttpPut("me/settings")]
    public Task<ActionResult<ApiResponse<UserSettingsDto>>> UpdateMySettings(
        [FromBody] UserSettingsDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new UpdateMySettingsCommand(dto), cancellationToken, "Settings saved.");

    [HttpGet("{id:long}")]
    public Task<ActionResult<ApiResponse<UserGetDto>>> GetById(
        long id,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetUserByIdQuery(id), cancellationToken);

    [HttpGet]
    [Authorize(Policy = AuthPolicies.RequireAdmin)]
    public Task<ActionResult<ApiResponse<IReadOnlyList<UserGetDto>>>> GetAll(
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetAllUsersQuery(), cancellationToken);

    [HttpPut("{id:long}")]
    public Task<ActionResult<ApiResponse<UserGetDto>>> Update(
        long id,
        [FromBody] UserUpdateDto dto,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new UpdateUserCommand(id, dto), cancellationToken, "Profile updated successfully.");

    [HttpPatch("{id:long}/status")]
    [Authorize(Policy = AuthPolicies.RequireAdmin)]
    public Task<ActionResult<ApiResponse<string>>> SetActiveStatus(
        long id,
        [FromQuery] bool isActive,
        CancellationToken cancellationToken) =>
        ExecuteAsync(new SetUserActiveStatusCommand(id, isActive), cancellationToken);
}
