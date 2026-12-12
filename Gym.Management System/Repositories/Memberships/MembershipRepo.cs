using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Management_System.Repositories.Memberships
{
    public class MembershipRepo : IMembershipRepo
    {
        private readonly AppDbContext _db;

        public MembershipRepo(AppDbContext db)
        {
            _db = db;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> con, CancellationToken ct)
        {
           return await _db.MemberShips.AnyAsync(con, ct);
        }
    }
}
