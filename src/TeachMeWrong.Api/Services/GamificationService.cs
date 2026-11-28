using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class GamificationService : IGamificationService
{
    private readonly IGamificationRepository _gamificationRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<GamificationService> _logger;

    public GamificationService(
        IGamificationRepository gamificationRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        ILogger<GamificationService> logger)
    {
        _gamificationRepository = gamificationRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public Task AwardExperienceAsync(long userId, int experiencePoints, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Awarded {Exp} XP to user {UserId}", experiencePoints, userId);
        return Task.CompletedTask;
    }

    public async Task CheckAndAwardAchievementsAsync(long userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetUserWithProgressAsync(userId, cancellationToken);
        if (user == null) return;

        var allAchievements = await _gamificationRepository.GetAllAchievementsAsync(cancellationToken);

        // Check 1: "First Blood" (at least 1 passed exercise attempt)
        if (user.ExerciseAttempts.Any(a => a.Status == ExerciseAttemptStatus.Assessed && a.Assessments.Any(x => x.Passed)))
        {
            var firstBlood = allAchievements.FirstOrDefault(a => a.Name.Contains("First Blood", StringComparison.OrdinalIgnoreCase));
            if (firstBlood != null && !await _gamificationRepository.HasAchievementAsync(userId, firstBlood.AchievementId, cancellationToken))
            {
                await _gamificationRepository.AwardAchievementAsync(new UserAchievement
                {
                    UserId = userId,
                    AchievementId = firstBlood.AchievementId
                }, cancellationToken);
            }
        }

        // Check 2: "Bug Hunter" (at least 5 passed exercise attempts)
        if (user.ExerciseAttempts.Count(a => a.Status == ExerciseAttemptStatus.Assessed && a.Assessments.Any(x => x.Passed)) >= 5)
        {
            var bugHunter = allAchievements.FirstOrDefault(a => a.Name.Contains("Bug Hunter", StringComparison.OrdinalIgnoreCase));
            if (bugHunter != null && !await _gamificationRepository.HasAchievementAsync(userId, bugHunter.AchievementId, cancellationToken))
            {
                await _gamificationRepository.AwardAchievementAsync(new UserAchievement
                {
                    UserId = userId,
                    AchievementId = bugHunter.AchievementId
                }, cancellationToken);
            }
        }

        // Check 3: "Project Architect" (at least 1 approved project submission)
        if (user.ProjectSubmissions.Any(s => s.Status == ProjectSubmissionStatus.Passed))
        {
            var architect = allAchievements.FirstOrDefault(a => a.Name.Contains("Project Architect", StringComparison.OrdinalIgnoreCase));
            if (architect != null && !await _gamificationRepository.HasAchievementAsync(userId, architect.AchievementId, cancellationToken))
            {
                await _gamificationRepository.AwardAchievementAsync(new UserAchievement
                {
                    UserId = userId,
                    AchievementId = architect.AchievementId
                }, cancellationToken);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Achievement>> GetAllAchievementsAsync(CancellationToken cancellationToken = default) =>
        await _gamificationRepository.GetAllAchievementsAsync(cancellationToken);

    public async Task<IReadOnlyList<UserAchievement>> GetUserAchievementsAsync(long userId, CancellationToken cancellationToken = default) =>
        await _gamificationRepository.GetUserAchievementsAsync(userId, cancellationToken);

    public async Task<IReadOnlyList<User>> GetLeaderboardAsync(int top = 20, CancellationToken cancellationToken = default) =>
        await _gamificationRepository.GetLeaderboardAsync(Math.Clamp(top, 1, 100), cancellationToken);
}
