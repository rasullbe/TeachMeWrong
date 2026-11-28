using Microsoft.EntityFrameworkCore;
using TeachMeWrong.Api.Configurations.Settings;
using TeachMeWrong.Api.Data;

namespace TeachMeWrong.Api.Data;

public static class DatabaseMigrator
{
    public static async Task ApplyAsync(
        AppDbContext db,
        ILogger logger,
        SeedAdminSettings seedAdmin,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Ensuring PostgreSQL database schema...");

        var migrations = db.Database.GetMigrations();
        if (migrations.Any())
        {
            var pending = await db.Database.GetPendingMigrationsAsync(cancellationToken);
            if (pending.Any())
            {
                logger.LogInformation("Applying {Count} pending EF migration(s)...", pending.Count());
                await db.Database.MigrateAsync(cancellationToken);
            }
            else
            {
                logger.LogInformation("Database schema is up to date.");
            }
        }
        else
        {
            logger.LogInformation("No migrations found. Ensuring database schema exists...");
            await db.Database.EnsureCreatedAsync(cancellationToken);
        }

        logger.LogInformation("Database schema is ready.");

        await DbInitializer.SeedAsync(db, logger, seedAdmin, cancellationToken);
    }
}
