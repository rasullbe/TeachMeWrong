using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Constants;
using TeachMeWrong.Api.LearningPath;
using TeachMeWrong.Api.Repositories;
using TeachMeWrong.Api.Services;

namespace TeachMeWrong.Api.Configurations;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddTeachMeWrongServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        // Strongly-typed options
        services.Configure<AiTeacherSettings>(configuration.GetSection(AiTeacherSettings.SectionName));
        services.Configure<AiExaminerSettings>(configuration.GetSection(AiExaminerSettings.SectionName));
        services.Configure<AiUsageLimitSettings>(configuration.GetSection(AiUsageLimitSettings.SectionName));
        services.Configure<SeedAdminSettings>(configuration.GetSection(SeedAdminSettings.SectionName));
        services.Configure<CodeExecutorSettings>(configuration.GetSection(CodeExecutorSettings.SectionName));
        services.Configure<SmtpSettings>(configuration.GetSection(SmtpSettings.SectionName));
        services.Configure<AccountRecoverySettings>(configuration.GetSection(AccountRecoverySettings.SectionName));

        // Catalog
        services.AddSingleton<ILearningPathCatalog, LearningPathCatalog>();

        // Infrastructure & Repositories
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICurriculumRepository, CurriculumRepository>();
        services.AddScoped<IExerciseRepository, ExerciseRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IAiPromptVersionRepository, AiPromptVersionRepository>();
        services.AddScoped<IGamificationRepository, GamificationRepository>();
        services.AddScoped<IFriendshipRepository, FriendshipRepository>();
        services.AddScoped<IUserSettingsRepository, UserSettingsRepository>();
        services.AddScoped<IAccountTokenRepository, AccountTokenRepository>();

        // Security & User Services
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAiUsageLimiter, AiUsageLimiter>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IUserSettingsService, UserSettingsService>();
        services.AddScoped<IFriendService, FriendService>();
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IAccountRecoveryService, AccountRecoveryService>();

        // AI provider transport (Gemini / Groq)
        services.AddHttpClient("TeachMeWrongAi", client =>
        {
            // Per-provider timeouts come from Ai*Settings and are enforced by the client CTS.
            client.Timeout = System.Threading.Timeout.InfiniteTimeSpan;
        });
        services.AddScoped<IAiCompletionClient, AiCompletionClient>();

        var executorSettings = new CodeExecutorSettings();
        configuration.GetSection(CodeExecutorSettings.SectionName).Bind(executorSettings);
        services.AddHttpClient("CodeExecutor", client =>
        {
            client.Timeout = TimeSpan.FromSeconds(Math.Max(5, executorSettings.TimeoutSeconds));
        });

        // Domain & AI Services
        services.AddScoped<ICurriculumService, CurriculumService>();
        services.AddScoped<IAiTeacherService, AiTeacherService>();
        services.AddScoped<ITeachMeWrongExerciseService, TeachMeWrongExerciseService>();
        services.AddScoped<IAiExaminerService, AiExaminerService>();
        services.AddScoped<IAutomatedCodeChecker, AutomatedCodeChecker>();
        services.AddScoped<IProjectEvaluationPipeline, ProjectEvaluationPipeline>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IGamificationService, GamificationService>();
        services.AddScoped<ICodeExecutionService, CodeExecutionService>();
        services.AddScoped<IAiPromptService, AiPromptService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IAnalyticsService, AnalyticsService>();

        return services;
    }

    public static IServiceCollection AddTeachMeWrongCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var corsSettings = new CorsSettings();
        configuration.GetSection(CorsSettings.SectionName).Bind(corsSettings);

        var origins = corsSettings.AllowedOrigins
            .Where(origin => !string.IsNullOrWhiteSpace(origin))
            .Select(origin => origin.Trim().TrimEnd('/'))
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        services.AddCors(options =>
        {
            options.AddPolicy(AppConstants.CorsPolicyName, policy =>
            {
                if (origins.Length == 0)
                {
                    return;
                }

                policy
                    .WithOrigins(origins)
                    .WithHeaders("Authorization", "Content-Type")
                    .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
                    .WithExposedHeaders("Retry-After");
            });
        });

        return services;
    }

    public static IServiceCollection AddTeachMeWrongRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.Headers["Retry-After"] = "60";
                await context.HttpContext.Response.WriteAsJsonAsync(
                    new
                    {
                        statusCode = StatusCodes.Status429TooManyRequests,
                        message = "Too many requests. Please slow down.",
                        code = "RATE_LIMIT_EXCEEDED"
                    },
                    cancellationToken);
            };

            // Broad per-IP ceiling for every endpoint.
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            {
                var key = ClientKey(context);
                return RateLimitPartition.GetFixedWindowLimiter(
                    key,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 600,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });

            // Stricter policy for login/registration to slow credential stuffing.
            options.AddPolicy(RateLimitPolicies.Auth, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    ClientKey(context),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(10),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));

            // Code execution is interactive but expensive; keep it separate from login abuse limits.
            options.AddPolicy(RateLimitPolicies.Execution, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    ClientKey(context),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 60,
                        Window = TimeSpan.FromMinutes(10),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));

            // Password/email token requests and redemptions are abuse-sensitive.
            options.AddPolicy(RateLimitPolicies.Recovery, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    ClientKey(context),
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(10),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    }));
        });

        return services;
    }

    private static string ClientKey(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
}
