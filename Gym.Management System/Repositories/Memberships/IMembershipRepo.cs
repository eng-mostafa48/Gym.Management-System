using Gym.Management_System.Entities;
using System.Linq.Expressions;

namespace Gym.Management_System.Repositories.Memberships
{
    public interface IMembershipRepo
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> con, CancellationToken ct);
    }
}
