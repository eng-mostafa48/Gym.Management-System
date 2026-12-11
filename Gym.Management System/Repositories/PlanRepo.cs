using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym.Management_System.Repositories
{
    public class PlanRepo : IPlanRepo
    {
        private readonly AppDbContext _db;
        public PlanRepo(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        => await _db.Plans.AsNoTracking().ToListAsync();
    }
}
