using Gym.Management_System.Entities;

namespace Gym.Management_System.Repositories.Trainers
{
    public interface ITrainerRepo
    {
        Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken cancellationToken = default);
        Task<Trainer?> GetTrainerById(int id, CancellationToken ct = default);
    }
}
