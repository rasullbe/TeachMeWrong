using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetUserWithProgressAsync(long userId, CancellationToken cancellationToken = default);
    Task<User?> GetUserWithAchievementsAsync(long userId, CancellationToken cancellationToken = default);
}
