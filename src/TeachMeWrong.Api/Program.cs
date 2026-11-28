using Microsoft.Extensions.Options;
using Serilog;
using TeachMeWrong.Api.Configurations;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Constants;
using TeachMeWrong.Api.Data;
using TeachMeWrong.Api.Filters;
using TeachMeWrong.Api.Middlewares;

namespace TeachMeWrong.Api;

public class Program
{
    public static async Task Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        try
        {
            var builder = WebApplication.CreateBuilder(args);

            // Bound request bodies; large AI prompts/uploads must be explicitly streamed if ever needed.
            builder.WebHost.ConfigureKestrel(options =>
            {
                options.Limits.MaxRequestBodySize = 1_000_000;
            });

            // Local secrets override appsettings.*. Ignored by git.
            // Load from content root (dotnet run) and build output (published/direct DLL).
            builder.Configuration.AddJsonFile(
                Path.Combine(builder.Environment.ContentRootPath, "appsettings.Secrets.json"),
                optional: true,
                reloadOnChange: true);
            builder.Configuration.AddJsonFile(
                Path.Combine(AppContext.BaseDirectory, "appsettings.Secrets.json"),
                optional: true,
                reloadOnChange: true);

            // Re-add runtime sources so env vars / CLI still win over the secrets file.
            builder.Configuration.AddEnvironmentVariables();
            builder.Configuration.AddCommandLine(args);

            builder.Host.UseSerilog((context, services, configuration) =>
            {
                var logsDir = Path.Combine(context.HostingEnvironment.ContentRootPath, "logs");
                Directory.CreateDirectory(logsDir);

                configuration
                    .ReadFrom.Configuration(context.Configuration)
                    .Enrich.FromLogContext()
                    .WriteTo.Console(
                        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
                    .WriteTo.File(
                        Path.Combine(logsDir, "teachmewrong-.log"),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 14,
                        shared: true);
            });

            // Add Infrastructure & Business Services matching Stylora architecture
            builder.Services.AddScoped<ApiExceptionFilter>();
            builder.Services.AddControllers(options =>
                {
                    options.Filters.AddService<ApiExceptionFilter>();
                })
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                    options.JsonSerializerOptions.PropertyNamingPolicy = null;
                    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                });

            builder.Services.AddTeachMeWrongDatabase(builder.Configuration);
            builder.Services.AddTeachMeWrongAuth(builder.Configuration);
            builder.Services.AddTeachMeWrongCqrs();
            builder.Services.AddTeachMeWrongSwagger();
            builder.Services.AddTeachMeWrongCors(builder.Configuration);
            builder.Services.AddTeachMeWrongServices(builder.Configuration);
            builder.Services.AddTeachMeWrongRateLimiting();

            var app = builder.Build();

            // Auto-migrate & seed database schema on startup
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                var seedAdmin = scope.ServiceProvider.GetRequiredService<IOptions<SeedAdminSettings>>().Value;
                await DatabaseMigrator.ApplyAsync(db, logger, seedAdmin);
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
                app.UseHttpsRedirection();
            }

            // Global error handling & security middleware pipeline
            app.UseMiddleware<ExceptionMiddleware>();
            app.UseMiddleware<SecurityHeadersMiddleware>();
            app.UseRateLimiter();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TEACH ME WRONG API v1");
                    c.RoutePrefix = "swagger";
                });
            }

            app.UseCors(AppConstants.CorsPolicyName);
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            Log.Information("TEACH ME WRONG API started successfully.");
            await app.RunAsync();
        }
        catch (HostAbortedException)
        {
            // EF Core design-time tooling aborts host probing after Build(). Expected for `dotnet ef`.
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "TEACH ME WRONG host terminated unexpectedly.");
            throw;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}
