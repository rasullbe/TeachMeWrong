using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class UserSettingsService : IUserSettingsService
{
    private readonly IUserRepository _users;
    private readonly IUserSettingsRepository _settings;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public UserSettingsService(
        IUserRepository users,
        IUserSettingsRepository settings,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _users = users;
        _settings = settings;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<UserSettingsDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var userId = GetActorId();
        var user = await _users.GetByIdAsync(userId, cancellationToken)
                   ?? throw new NotFoundException("User", userId);
        var directions = await _settings.GetDirectionsAsync(userId, cancellationToken);

        return new UserSettingsDto
        {
            Bio = user.Bio,
            LearningDirections = directions.ToList(),
            ProfileIsPublic = user.ProfileIsPublic,
            ShowEmailToFriends = user.ShowEmailToFriends,
            AllowFriendRequests = user.AllowFriendRequests,
            EmailNotificationsEnabled = user.EmailNotificationsEnabled,
            AchievementNotificationsEnabled = user.AchievementNotificationsEnabled,
            FriendRequestNotificationsEnabled = user.FriendRequestNotificationsEnabled
        };
    }

    public async Task<UserSettingsDto> UpdateAsync(UserSettingsDto dto, CancellationToken cancellationToken = default)
    {
        var userId = GetActorId();
        var user = await _users.GetByIdAsync(userId, cancellationToken)
                   ?? throw new NotFoundException("User", userId);

        var directions = NormalizeDirections(dto.LearningDirections);
        var bio = dto.Bio?.Trim();
        if (bio?.Length > 500)
        {
            throw new ValidationException("Bio cannot exceed 500 characters.");
        }

        user.Bio = string.IsNullOrWhiteSpace(bio) ? null : bio;
        user.ProfileIsPublic = dto.ProfileIsPublic;
        user.ShowEmailToFriends = dto.ShowEmailToFriends;
        user.AllowFriendRequests = dto.AllowFriendRequests;
        user.EmailNotificationsEnabled = dto.EmailNotificationsEnabled;
        user.AchievementNotificationsEnabled = dto.AchievementNotificationsEnabled;
        user.FriendRequestNotificationsEnabled = dto.FriendRequestNotificationsEnabled;

        await _settings.ReplaceDirectionsAsync(userId, directions, cancellationToken);
        await _users.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserSettingsDto
        {
            Bio = user.Bio,
            LearningDirections = directions.ToList(),
            ProfileIsPublic = user.ProfileIsPublic,
            ShowEmailToFriends = user.ShowEmailToFriends,
            AllowFriendRequests = user.AllowFriendRequests,
            EmailNotificationsEnabled = user.EmailNotificationsEnabled,
            AchievementNotificationsEnabled = user.AchievementNotificationsEnabled,
            FriendRequestNotificationsEnabled = user.FriendRequestNotificationsEnabled
        };
    }

    private static IReadOnlyList<string> NormalizeDirections(IEnumerable<string>? source)
    {
        var values = (source ?? [])
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (values.Count > 10)
        {
            throw new ValidationException("At most 10 learning directions are allowed.");
        }

        if (values.Any(value => value.Length > 100))
        {
            throw new ValidationException("A learning direction cannot exceed 100 characters.");
        }

        return values;
    }

    private long GetActorId() => _currentUser.UserId ?? throw new UnauthorizedException();
}
