using Microsoft.EntityFrameworkCore.Storage;
using TeachMeWrong.Api.Data;

namespace TeachMeWrong.Api.Repositories;

public interface IUnitOfWork : IDisposable
{
    AppDbContext Context { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
