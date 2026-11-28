using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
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

    public async Task AwardExperienceAsync(
        long userId,
        int experiencePoints,
        ExperienceAwardSource sourceType,
        long sourceId,
        string reason,
        CancellationToken cancellationToken = default)
    {
        if (experiencePoints <= 0)
        {
            throw new ValidationException("Experience reward must be positive.");
        }

        if (sourceId <= 0)
        {
            throw new ValidationException("An experience award requires a real source id.");
        }

        if (await _gamificationRepository.HasExperienceAwardAsync(userId, sourceType, sourceId, cancellationToken))
        {
            _logger.LogInformation(
                "Experience award already exists for user {UserId}, source {SourceType}/{SourceId}",
                userId,
                sourceType,
                sourceId);
            return;
        }

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken)
                   ?? throw new NotFoundException("User", userId);

        await _gamificationRepository.AwardExperienceAsync(new ExperienceAward
        {
            UserId = userId,
            SourceType = sourceType,
            SourceId = sourceId,
            Points = experiencePoints,
            Reason = string.IsNullOrWhiteSpace(reason) ? sourceType.ToString() : reason.Trim()
        }, cancellationToken);

        user.ExperiencePoints = checked(user.ExperiencePoints + experiencePoints);
        await _userRepository.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Awarded {Exp} XP to user {UserId} for {SourceType}/{SourceId}",
            experiencePoints,
            userId,
            sourceType,
            sourceId);
    }

    public async Task CheckAndAwardAchievementsAsync(long userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetUserWithProgressAsync(userId, cancellationToken);
        if (user == null) return;

        var allAchievements = await _gamificationRepository.GetAllAchievementsAsync(cancellationToken);

        // "First Blood": at least one genuinely passed exercise attempt.
        if (user.ExerciseAttempts.Any(a => a.Status == ExerciseAttemptStatus.Assessed && a.Assessments.Any(x => x.Passed)))
        {
            var firstBlood = allAchievements.FirstOrDefault(a => a.Name.Contains("First Blood", StringComparison.OrdinalIgnoreCase));
            await AwardAchievementOnceAsync(userId, firstBlood, cancellationToken);
        }

        // "Bug Hunter": at least 5 genuinely passed exercise attempts.
        if (user.ExerciseAttempts.Count(a => a.Status == ExerciseAttemptStatus.Assessed && a.Assessments.Any(x => x.Passed)) >= 5)
        {
            var bugHunter = allAchievements.FirstOrDefault(a => a.Name.Contains("Bug Hunter", StringComparison.OrdinalIgnoreCase));
            await AwardAchievementOnceAsync(userId, bugHunter, cancellationToken);
        }

        // "Project Architect": at least one passed project evaluation.
        if (user.ProjectSubmissions.Any(s => s.Status == ProjectSubmissionStatus.Passed || s.FinalEvaluations.Any(e => e.Passed)))
        {
            var architect = allAchievements.FirstOrDefault(a => a.Name.Contains("Project Architect", StringComparison.OrdinalIgnoreCase));
            await AwardAchievementOnceAsync(userId, architect, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task AwardAchievementOnceAsync(long userId, Achievement? achievement, CancellationToken cancellationToken)
    {
        if (achievement == null ||
            await _gamificationRepository.HasAchievementAsync(userId, achievement.AchievementId, cancellationToken))
        {
            return;
        }

        await _gamificationRepository.AwardAchievementAsync(new UserAchievement
        {
            UserId = userId,
            AchievementId = achievement.AchievementId
        }, cancellationToken);

        if (achievement.ExperienceReward > 0)
        {
            await AwardExperienceAsync(
                userId,
                achievement.ExperienceReward,
                ExperienceAwardSource.Achievement,
                achievement.AchievementId,
                $"Achievement: {achievement.Name}",
                cancellationToken);
        }
    }

    public async Task<IReadOnlyList<Achievement>> GetAllAchievementsAsync(CancellationToken cancellationToken = default) =>
        await _gamificationRepository.GetAllAchievementsAsync(cancellationToken);

    public async Task<IReadOnlyList<UserAchievement>> GetUserAchievementsAsync(long userId, CancellationToken cancellationToken = default) =>
        await _gamificationRepository.GetUserAchievementsAsync(userId, cancellationToken);

    public async Task<IReadOnlyList<User>> GetLeaderboardAsync(int top = 20, CancellationToken cancellationToken = default) =>
        await _gamificationRepository.GetLeaderboardAsync(Math.Clamp(top, 1, 100), cancellationToken);
}
