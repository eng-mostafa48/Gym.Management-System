using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym.Management_System.Repositories.Plans
{
    public class PlanRepo : IPlanRepo
    {
        private readonly AppDbContext _db;
        public PlanRepo(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Plan?> GetPlanByIdAsync(int PlanId, CancellationToken ct = default)
        {
            return await _db.Plans.FindAsync([PlanId], ct);
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        => await _db.Plans.AsNoTracking().ToListAsync();

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
