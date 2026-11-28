using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Features.Gamification.GetAllAchievements;
using TeachMeWrong.Api.Features.Gamification.GetLeaderboard;
using TeachMeWrong.Api.Features.Gamification.GetMyAchievements;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Controllers;

[Route("api/[controller]")]
public class GamificationController : ApiControllerBase
{
    public GamificationController(ISender sender, ICurrentUserService currentUser)
        : base(sender, currentUser)
    {
    }

    [HttpGet("achievements")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<Achievement>>>> GetAllAchievements(
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetAllAchievementsQuery(), cancellationToken);

    [Authorize]
    [HttpGet("my-achievements")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<UserAchievement>>>> GetMyAchievements(
        CancellationToken cancellationToken) =>
        ExecuteAsync(new GetMyAchievementsQuery(TryGetUserId() ?? 0), cancellationToken);

    [HttpGet("leaderboard")]
    public Task<ActionResult<ApiResponse<IReadOnlyList<LeaderboardEntryDto>>>> GetLeaderboard(
        [FromQuery] int top = 20,
        CancellationToken cancellationToken = default) =>
        ExecuteAsync(new GetLeaderboardQuery(top), cancellationToken);
}
