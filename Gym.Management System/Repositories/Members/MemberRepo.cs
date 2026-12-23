using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Gym.Management_System.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Linq.Expressions;

namespace Gym.Management_System.Repositories.Members
{
    public class MemberRepo : IMemberRepo

    {
        private readonly AppDbContext _db;

        public MemberRepo(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
          return await  _db.Members.AnyAsync(predicate, ct);
        }

        public async Task<int> CreateAsync(Member member, CancellationToken ct = default)
        {
             _db.Members.Add(member);

            try
            {
                return await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression, bool Tracked = false, CancellationToken ct = default)
        {
            if (Tracked)
                return await _db.Members.FirstOrDefaultAsync(expression, ct);

            return await _db.Members.AsNoTracking().FirstOrDefaultAsync(expression, ct);
            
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
