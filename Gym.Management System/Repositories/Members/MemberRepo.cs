using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Gym.Management_System.Repositories.Generic;
using Gym.Management_System.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Gym.Management_System.Repositories.Members
{
    public class MemberRepo : GenericRepo<Member>,IMemberRepo

    {
        private readonly AppDbContext _db;

        public MemberRepo(AppDbContext db) : base(db)
        {
            _db = db;
        }


        public async Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, CancellationToken ct = default)
        => await _db.Members.Include(m => m.MemberSubscriptions
            .Where(ms=>ms.EndDate > DateTime.UtcNow)
            .OrderBy(ms=>ms.StartDate)
            .Take(1))
            .ThenInclude(ms=>ms.Plan)
            .FirstOrDefaultAsync(m=>m.Id == id);

      
    }
}
