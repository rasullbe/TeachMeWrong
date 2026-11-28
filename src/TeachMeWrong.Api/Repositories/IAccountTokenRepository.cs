using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public interface IAccountTokenRepository
{
    Task AddAsync(AccountToken token, CancellationToken cancellationToken = default);
    Task<AccountToken?> FindAsync(string tokenHash, AccountTokenType type, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AccountToken>> GetActiveAsync(long userId, AccountTokenType type, CancellationToken cancellationToken = default);
}
