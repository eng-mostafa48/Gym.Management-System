using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Gym.Management_System.ViewModels.MemberViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System.Linq.Expressions;
using System.Threading.Tasks;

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
            return await _SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _db.Members.Remove(member);
            return await _SaveChangesAsync(ct);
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

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _SaveChangesAsync(ct);
        }

        private async Task<int> _SaveChangesAsync(CancellationToken ct = default)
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
