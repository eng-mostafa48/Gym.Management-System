using Gym.Management_System.Contexts;
using Gym.Management_System.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace Gym.Management_System
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedingDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            

            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

            if(pendingMigrations.Any())
            {
                logger.LogInformation($"Applying {pendingMigrations.Count()} Migrations");
                await dbContext.Database.MigrateAsync();
            }

            var path = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, path, logger);
        }
    }
}
