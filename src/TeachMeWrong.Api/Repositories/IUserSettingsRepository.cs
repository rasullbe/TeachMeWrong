namespace TeachMeWrong.Api.Repositories;

public interface IUserSettingsRepository
{
    Task<IReadOnlyList<string>> GetDirectionsAsync(long userId, CancellationToken cancellationToken = default);
    Task ReplaceDirectionsAsync(long userId, IEnumerable<string> directions, CancellationToken cancellationToken = default);
}
