using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;
namespace TeachMeWrong.Api.Services;

public interface IUserService
{
    Task<UserGetDto> GetByIdAsync(long userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<UserGetDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<UserGetDto> UpdateAsync(long userId, UserUpdateDto dto, CancellationToken cancellationToken = default);
    Task SetActiveStatusAsync(long userId, bool isActive, CancellationToken cancellationToken = default);
}
