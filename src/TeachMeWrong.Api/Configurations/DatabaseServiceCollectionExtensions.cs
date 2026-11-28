using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Data;

namespace TeachMeWrong.Api.Configurations;

public static class DatabaseServiceCollectionExtensions
{
    public static IServiceCollection AddTeachMeWrongDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=teachmewrong;Username=postgres;Password=postgres";

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.CommandTimeout(30);
                npgsql.EnableRetryOnFailure(3);
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
            }));

        return services;
    }
}
