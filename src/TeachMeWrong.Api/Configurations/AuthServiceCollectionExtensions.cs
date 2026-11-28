using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Constants;
using TeachMeWrong.Api.Data;

namespace TeachMeWrong.Api.Configurations;

public static class AuthServiceCollectionExtensions
{
    public static IServiceCollection AddTeachMeWrongAuth(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSettings = new JwtSettings();
        configuration.GetSection(JwtSettings.SectionName).Bind(jwtSettings);
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        var secret = jwtSettings.Secret?.Trim() ?? string.Empty;
        if (secret.Length < 32 ||
            secret.StartsWith("CHANGE_ME", StringComparison.OrdinalIgnoreCase) ||
            secret.StartsWith("REPLACE_", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Jwt:Secret must be a real random secret of at least 32 characters. " +
                "Set it in appsettings.Secrets.json or the Jwt__Secret environment variable.");
        }

        var key = Encoding.UTF8.GetBytes(secret);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = true;
            options.SaveToken = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,
                ValidateLifetime = true,
                NameClaimType = ClaimTypes.NameIdentifier,
                RoleClaimType = ClaimTypes.Role,
                ClockSkew = TimeSpan.Zero
            };

            // Reject stale tokens immediately after deactivation, demotion, or password change.
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    var userClaim = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    var roleClaim = context.Principal?.FindFirst(ClaimTypes.Role)?.Value;
                    var versionClaim = context.Principal?.FindFirst(AppConstants.TokenVersionClaim)?.Value;

                    if (!long.TryParse(userClaim, out var userId) ||
                        !int.TryParse(versionClaim, out var tokenVersion) ||
                        string.IsNullOrEmpty(roleClaim))
                    {
                        context.Fail("Invalid token claims.");
                        return;
                    }

                    var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                    var user = await db.Users
                        .AsNoTracking()
                        .Where(u => u.UserId == userId)
                        .Select(u => new { u.IsActive, u.TokenVersion, u.Role })
                        .FirstOrDefaultAsync();

                    if (user == null ||
                        !user.IsActive ||
                        user.TokenVersion != tokenVersion ||
                        !string.Equals(user.Role, roleClaim, StringComparison.OrdinalIgnoreCase))
                    {
                        context.Fail("Token is no longer valid.");
                    }
                }
            };
        });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthPolicies.RequireAdmin, policy =>
                policy.RequireRole("Admin", "Owner"));

            options.AddPolicy(AuthPolicies.RequireUser, policy =>
                policy.RequireAuthenticatedUser());
        });

        return services;
    }
}
