using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Dtos;
using TeachMeWrong.Api.Entities;
using TeachMeWrong.Api.Exceptions;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Tests;

public class AccountTokenLifecycleTests
{
    [Fact]
    public async Task ResetToken_CanBeUsedOnlyOnce()
    {
        var fixture = CreateFixture(out var user, out var tokens, out var sender);

        await fixture.Service.RequestPasswordResetAsync(new ForgotPasswordDto { Email = user.Email });
        var token = ExtractToken(sender.LastBody!);
        Assert.Single(tokens.Tokens);
        Assert.NotEqual(token, tokens.Tokens[0].TokenHash);
        Assert.Equal(64, tokens.Tokens[0].TokenHash.Length);

        await fixture.Service.ResetPasswordAsync(new ResetPasswordDto
        {
            Token = token,
            NewPassword = "StrongPassword1!"
        });

        Assert.True(fixture.Hasher.Verify("StrongPassword1!", user.PasswordHash));
        Assert.NotNull(tokens.Tokens[0].UsedAt);

        await Assert.ThrowsAsync<ValidationException>(() => fixture.Service.ResetPasswordAsync(
            new ResetPasswordDto { Token = token, NewPassword = "AnotherPassword1!" }));
    }

    [Fact]
    public async Task ExpiredToken_IsRejected()
    {
        var fixture = CreateFixture(out var user, out var tokens, out var sender);

        await fixture.Service.RequestPasswordResetAsync(new ForgotPasswordDto { Email = user.Email });
        var token = ExtractToken(sender.LastBody!);
        tokens.Tokens[0].ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-1);

        await Assert.ThrowsAsync<ValidationException>(() => fixture.Service.ResetPasswordAsync(
            new ResetPasswordDto { Token = token, NewPassword = "StrongPassword1!" }));
    }

    [Fact]
    public async Task SmtpNotConfigured_ReturnsExplicitConfigurationError()
    {
        var fixture = CreateFixture(out var user, out _, out var sender);
        sender.IsConfigured = false;

        var exception = await Assert.ThrowsAsync<AppException>(() =>
            fixture.Service.RequestPasswordResetAsync(new ForgotPasswordDto { Email = user.Email }));

        Assert.Equal("SMTP_NOT_CONFIGURED", exception.ErrorCode);
    }

    private static (IAccountRecoveryService Service, IPasswordHasher Hasher) CreateFixture(
        out User user,
        out FakeAccountTokenRepository tokens,
        out FakeEmailSender sender)
    {
        var hasher = new PasswordHasher();
        user = new User
        {
            UserId = 1,
            Email = "student@example.test",
            FirstName = "Test",
            LastName = "User",
            PasswordHash = hasher.Hash("OldPassword1!")
        };
        tokens = new FakeAccountTokenRepository();
        sender = new FakeEmailSender();
        var unitOfWork = new FakeUnitOfWork();
        var settings = Options.Create(new AccountRecoverySettings
        {
            FrontendBaseUrl = "https://app.example.test",
            PasswordResetTokenMinutes = 30,
            EmailVerificationTokenMinutes = 1440
        });

        var service = new AccountRecoveryService(
            new FakeUserRepository(user),
            tokens,
            unitOfWork,
            hasher,
            sender,
            new FakeCurrentUserService(user.UserId),
            settings,
            NullLogger<AccountRecoveryService>.Instance);

        return (service, hasher);
    }

    private static string ExtractToken(string htmlBody)
    {
        var match = Regex.Match(htmlBody, "token=([^\"<]+)");
        Assert.True(match.Success, "Recovery email did not contain a token link.");
        return match.Groups[1].Value;
    }
}
