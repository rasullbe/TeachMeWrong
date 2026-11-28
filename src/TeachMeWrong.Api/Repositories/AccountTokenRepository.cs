using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Entities;

namespace TeachMeWrong.Api.Repositories;

public class AccountTokenRepository : IAccountTokenRepository
{
    private readonly AppDbContext _db;

    public AccountTokenRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(AccountToken token, CancellationToken cancellationToken = default) =>
        await _db.AccountTokens.AddAsync(token, cancellationToken);

    public Task<AccountToken?> FindAsync(string tokenHash, AccountTokenType type, CancellationToken cancellationToken = default) =>
        _db.AccountTokens
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash && t.TokenType == type, cancellationToken);

    public async Task<IReadOnlyList<AccountToken>> GetActiveAsync(
        long userId,
        AccountTokenType type,
        CancellationToken cancellationToken = default) =>
        await _db.AccountTokens
            .Where(t => t.UserId == userId && t.TokenType == type && t.UsedAt == null)
            .ToListAsync(cancellationToken);
}
