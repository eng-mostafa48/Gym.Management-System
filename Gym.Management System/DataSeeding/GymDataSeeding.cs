using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Threading.Tasks;

namespace Gym.Management_System.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(AppDbContext dbContext, string FilePath, ILogger logger, CancellationToken ct = default)
        {
            if (await dbContext.Plans.AnyAsync(ct))
            {
                logger.LogInformation("Plans already exist. Skipping seeding.");
                return;
            }
                
            try
            {
                var plans = await LoadDataFromJsonFileAsync<Plan>(FilePath, "plans.json", ct);
                if (plans.Count > 0)
                    dbContext.Plans.AddRange(plans);

                if(dbContext.ChangeTracker.HasChanges())
                {
                    await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation($"Plans Seeded Successfully: Plans Count = {plans.Count}");
                }
                
            }
            catch (Exception ex) 
            {
                logger.LogError(ex, "An Error Occurred while seeding");
                throw;
            }

        }

        private static async Task<List<T>> LoadDataFromJsonFileAsync<T>(string FilePath, string fileName, CancellationToken ct = default)
        {
            var path = Path.Combine(FilePath, fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Seed Data File Not Found: {path}");

            var data = await File.ReadAllTextAsync(path, ct);
            var plans = JsonSerializer.Deserialize<List<T>>(data);

            return plans ?? [];
        }

    }
}
