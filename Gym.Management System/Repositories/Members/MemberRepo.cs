using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Gym.Management_System.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore;

namespace Gym.Management_System.Repositories.Members
{
    public class MemberRepo : IMemberRepo

    {
        private readonly AppDbContext _db;

        public MemberRepo(AppDbContext db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        =>  await _db.Members.ToListAsync(ct);



        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, CancellationToken ct = default)
        => await _db.Members.Include(m => m.MemberSubscriptions
            .Where(ms=>ms.EndDate > DateTime.UtcNow)
            .OrderBy(ms=>ms.StartDate)
            .Take(1))
            .ThenInclude(ms=>ms.Plan)
            .FirstOrDefaultAsync(m=>m.Id == id);
    }
}
