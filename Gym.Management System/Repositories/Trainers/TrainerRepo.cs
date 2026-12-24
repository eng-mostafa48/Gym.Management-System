using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym.Management_System.Repositories.Trainers
{
    public class TrainerRepo(AppDbContext _context) : ITrainerRepo
    {
        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken cancellationToken = default)
        => await _context.Trainers.ToListAsync(cancellationToken);

        public async Task<Trainer?> GetTrainerById(int id, CancellationToken ct = default)
        => await _context.Trainers.FindAsync(id, ct);
    }
}
