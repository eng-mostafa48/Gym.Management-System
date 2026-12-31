using Gym.Management_System.Entities;
using System.Linq.Expressions;

namespace Gym.Management_System.Repositories.Generic
{
    public interface IGenericRepo<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        Task<int> CreateAsync(TEntity member, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> expression, bool Tracked = false, CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity trainer, CancellationToken ct = default);
    }
}
