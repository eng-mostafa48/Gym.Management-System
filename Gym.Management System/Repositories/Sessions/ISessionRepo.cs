using Gym.Management_System.Entities;
using System.Linq.Expressions;

namespace Gym.Management_System.Repositories.Sessions
{
    public interface ISessionRepo
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default);
    }
}
