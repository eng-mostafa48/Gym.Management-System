using Gym.Management_System.Entities;
using System.Linq.Expressions;

namespace Gym.Management_System.Repositories.Trainers
{
    public interface ITrainerRepo
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken cancellationToken = default);
        Task<Trainer?> GetTrainerById(int id, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
        Task<int> CreateAsync(Trainer member, CancellationToken ct = default);
    }
}
