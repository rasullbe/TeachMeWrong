using System.Net;
using Microsoft.Extensions.Options;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Repositories;

namespace TeachMeWrong.Api.Services;

public class AccountRecoveryService : IAccountRecoveryService
{
    private readonly IUserRepository _users;
    private readonly IAccountTokenRepository _tokens;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailSender _emailSender;
    private readonly ICurrentUserService _currentUser;
    private readonly AccountRecoverySettings _settings;
    private readonly ILogger<AccountRecoveryService> _logger;

    public AccountRecoveryService(
        IUserRepository users,
        IAccountTokenRepository tokens,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IEmailSender emailSender,
        ICurrentUserService currentUser,
        IOptions<AccountRecoverySettings> settings,
        ILogger<AccountRecoveryService> logger)
    {
        _users = users;
        _tokens = tokens;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _emailSender = emailSender;
        _currentUser = currentUser;
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task RequestPasswordResetAsync(ForgotPasswordDto dto, CancellationToken cancellationToken = default)
    {
        EnsureDeliveryConfigured();

        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, cancellationToken);

        // Always the same outcome for unknown addresses; no account enumeration.
        if (user == null)
        {
            _logger.LogInformation("Password reset requested for an unknown address");
            return;
        }

        var rawToken = AccountTokenHasher.Generate();
        var token = new AccountToken
        {
            UserId = user.UserId,
            TokenType = AccountTokenType.PasswordReset,
            TokenHash = AccountTokenHasher.Hash(rawToken),
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(Math.Max(1, _settings.PasswordResetTokenMinutes)),
            CreatedAt = DateTimeOffset.UtcNow
        };

        await RevokeActiveAsync(user.UserId, AccountTokenType.PasswordReset, cancellationToken);
        await _tokens.AddAsync(token, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var link = BuildLink("/reset-password", rawToken);
        await _emailSender.SendAsync(
            user.Email,
            "Reset your Teach Me Wrong password",
            $"<p>Hello {WebUtility.HtmlEncode(user.FirstName)},</p>" +
            $"<p>Use this link within {Math.Max(1, _settings.PasswordResetTokenMinutes)} minutes to reset your password:</p>" +
            $"<p><a href=\"{WebUtility.HtmlEncode(link)}\">Reset password</a></p>" +
            "<p>If you did not request this, ignore this email.</p>",
            cancellationToken);
    }

    public async Task ResetPasswordAsync(ResetPasswordDto dto, CancellationToken cancellationToken = default)
    {
        var token = await ConsumeTokenAsync(dto.Token, AccountTokenType.PasswordReset, cancellationToken);
        var user = await _users.GetByIdAsync(token.UserId, cancellationToken)
                   ?? throw new NotFoundException("User", token.UserId);

        user.PasswordHash = _passwordHasher.Hash(dto.NewPassword);
        user.TokenVersion++;
        await _users.UpdateAsync(user, cancellationToken);
        await RevokeActiveAsync(user.UserId, AccountTokenType.PasswordReset, cancellationToken, token);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RequestEmailVerificationAsync(CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedException();
        var user = await _users.GetByIdAsync(userId, cancellationToken)
                   ?? throw new NotFoundException("User", userId);

        if (user.EmailVerifiedAt.HasValue)
        {
            return;
        }

        EnsureDeliveryConfigured();

        var rawToken = AccountTokenHasher.Generate();
        var token = new AccountToken
        {
            UserId = user.UserId,
            TokenType = AccountTokenType.EmailVerification,
            TokenHash = AccountTokenHasher.Hash(rawToken),
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(Math.Max(1, _settings.EmailVerificationTokenMinutes)),
            CreatedAt = DateTimeOffset.UtcNow
        };

        await RevokeActiveAsync(user.UserId, AccountTokenType.EmailVerification, cancellationToken);
        await _tokens.AddAsync(token, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var link = BuildLink("/verify-email", rawToken);
        await _emailSender.SendAsync(
            user.Email,
            "Verify your Teach Me Wrong email",
            $"<p>Hello {WebUtility.HtmlEncode(user.FirstName)},</p>" +
            $"<p>Verify your email address within {Math.Max(1, _settings.EmailVerificationTokenMinutes)} minutes:</p>" +
            $"<p><a href=\"{WebUtility.HtmlEncode(link)}\">Verify email</a></p>",
            cancellationToken);
    }

    public async Task VerifyEmailAsync(VerifyEmailDto dto, CancellationToken cancellationToken = default)
    {
        var token = await ConsumeTokenAsync(dto.Token, AccountTokenType.EmailVerification, cancellationToken);
        var user = await _users.GetByIdAsync(token.UserId, cancellationToken)
                   ?? throw new NotFoundException("User", token.UserId);

        user.EmailVerifiedAt ??= DateTimeOffset.UtcNow;
        await _users.UpdateAsync(user, cancellationToken);
        await RevokeActiveAsync(user.UserId, AccountTokenType.EmailVerification, cancellationToken, token);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<AccountToken> ConsumeTokenAsync(
        string rawToken,
        AccountTokenType expectedType,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(rawToken) || rawToken.Length > 256)
        {
            throw new ValidationException("The account token is invalid.");
        }

        var hash = AccountTokenHasher.Hash(rawToken);
        var token = await _tokens.FindAsync(hash, expectedType, cancellationToken);

        if (token == null || token.UsedAt.HasValue || token.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            throw new ValidationException("The account token is invalid, expired or already used.");
        }

        return token;
    }

    private async Task RevokeActiveAsync(
        long userId,
        AccountTokenType type,
        CancellationToken cancellationToken,
        AccountToken? alreadyConsumed = null)
    {
        var active = await _tokens.GetActiveAsync(userId, type, cancellationToken);
        var now = DateTimeOffset.UtcNow;

        foreach (var token in active)
        {
            if (alreadyConsumed == null || token.AccountTokenId != alreadyConsumed.AccountTokenId)
            {
                token.UsedAt = now;
            }
        }

        if (alreadyConsumed != null)
        {
            alreadyConsumed.UsedAt = now;
        }
    }

    private string BuildLink(string path, string rawToken)
    {
        if (!_settings.IsConfigured)
        {
            throw new AppException(
                "AccountRecovery:FrontendBaseUrl is not configured.",
                HttpStatusCode.ServiceUnavailable,
                errorCode: "RECOVERY_FRONTEND_NOT_CONFIGURED");
        }

        return $"{_settings.FrontendBaseUrl.TrimEnd('/')}{path}?token={Uri.EscapeDataString(rawToken)}";
    }

    private void EnsureDeliveryConfigured()
    {
        if (!_emailSender.IsConfigured)
        {
            throw new AppException(
                "SMTP is not configured. Set Smtp:Host, Smtp:Port and Smtp:FromAddress before requesting account emails.",
                HttpStatusCode.ServiceUnavailable,
                errorCode: "SMTP_NOT_CONFIGURED");
        }
    }
}
