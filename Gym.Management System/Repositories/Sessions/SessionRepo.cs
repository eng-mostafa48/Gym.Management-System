using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Management_System.Repositories.Sessions
{
    public class SessionRepo(AppDbContext _context) : ISessionRepo
    {
        public async Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default)
        => await _context.Sessions.AnyAsync(predicate, ct);
    }
}
