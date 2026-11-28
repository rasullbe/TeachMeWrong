using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Mappings;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ICurrentUserService _currentUserService;

    public UserService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ICurrentUserService currentUserService)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _currentUserService = currentUserService;
    }

    public async Task<UserGetDto> GetByIdAsync(long userId, CancellationToken cancellationToken = default)
    {
        if (_currentUserService.UserId != userId && !_currentUserService.IsAdmin)
        {
            throw new ForbiddenException("You can only view your own profile.");
        }

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            throw new NotFoundException("User", userId);
        }

        return user.ToGetDto();
    }

    public async Task<IReadOnlyList<UserGetDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return users.Select(u => u.ToGetDto()).ToList();
    }

    public async Task<UserGetDto> UpdateAsync(long userId, UserUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            throw new NotFoundException("User", userId);
        }

        if (_currentUserService.UserId != userId && !_currentUserService.IsAdmin)
        {
            throw new ForbiddenException("You can only update your own profile.");
        }

        var isSelf = _currentUserService.UserId == userId;

        if (!string.IsNullOrWhiteSpace(dto.Role) && !_currentUserService.IsAdmin)
        {
            throw new ForbiddenException("Only administrators can change user roles.");
        }

        if (dto.IsActive.HasValue && !_currentUserService.IsAdmin)
        {
            throw new ForbiddenException("Only administrators can change account status.");
        }

        var email = dto.Email.Trim().ToLowerInvariant();
        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase) &&
            await _userRepository.EmailExistsAsync(email, cancellationToken))
        {
            throw new ConflictException($"User with email '{email}' already exists.");
        }

        var roleChanged = false;
        var statusChanged = false;

        user.FirstName = dto.FirstName.Trim();
        user.LastName = dto.LastName.Trim();
        user.Email = email;
        if (!string.IsNullOrWhiteSpace(dto.Role))
        {
            if (!Enum.TryParse<Roles>(dto.Role.Trim(), ignoreCase: true, out var role))
            {
                throw new ValidationException($"Unknown role '{dto.Role}'.");
            }

            roleChanged = !string.Equals(user.Role, role.ToString(), StringComparison.OrdinalIgnoreCase);
            user.Role = role.ToString();
        }

        if (dto.IsActive.HasValue)
        {
            statusChanged = user.IsActive != dto.IsActive.Value;
            user.IsActive = dto.IsActive.Value;
        }

        if (!string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            if (isSelf &&
                (string.IsNullOrWhiteSpace(dto.CurrentPassword) ||
                 !_passwordHasher.Verify(dto.CurrentPassword, user.PasswordHash)))
            {
                throw new ValidationException("Current password is incorrect.");
            }

            user.PasswordHash = _passwordHasher.Hash(dto.NewPassword);
            user.TokenVersion++;
        }
        else if (roleChanged || statusChanged)
        {
            user.TokenVersion++;
        }

        await _userRepository.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.ToGetDto();
    }

    public async Task SetActiveStatusAsync(long userId, bool isActive, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
        {
            throw new NotFoundException("User", userId);
        }

        if (user.IsActive != isActive)
        {
            user.IsActive = isActive;
            user.TokenVersion++;
        }

        await _userRepository.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
