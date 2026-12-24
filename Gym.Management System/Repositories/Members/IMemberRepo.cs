using Gym.Management_System.Entities;
using System.Linq.Expressions;

namespace Gym.Management_System.Repositories.Members
{
    public interface IMemberRepo
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);

        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id,  CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member,bool>> predicate, CancellationToken ct = default);

        Task<int> CreateAsync(Member member, CancellationToken ct = default);

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression, bool Tracked =false, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Member member, CancellationToken ct = default);

    }
}
