using TeachMeWrong.Api.Dtos;

namespace TeachMeWrong.Api.Services;

public interface IUserSettingsService
{
    Task<UserSettingsDto> GetAsync(CancellationToken cancellationToken = default);
    Task<UserSettingsDto> UpdateAsync(UserSettingsDto dto, CancellationToken cancellationToken = default);
}
