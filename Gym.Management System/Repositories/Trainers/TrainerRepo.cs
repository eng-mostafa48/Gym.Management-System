using Gym.Management_System.Contexts;
using Gym.Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym.Management_System.Repositories.Trainers
{
    public class TrainerRepo(AppDbContext _context) : ITrainerRepo
    {
        public async Task<IEnumerable<Trainer>> GetAllTrainersAsync(CancellationToken cancellationToken = default)
        => await _context.Trainers.ToListAsync(cancellationToken);

        public async Task<Trainer?> GetTrainerById(int id, CancellationToken ct = default)
        => await _context.Trainers.FindAsync(id, ct);

        public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
        {
            return await _context.Trainers.AnyAsync(predicate, ct);
        }

        public async Task<int> CreateAsync(Trainer trainer, CancellationToken ct = default)
        {
            _context.Trainers.Add(trainer);
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine($"Could not update {ex.Message}");
                return 0;
            }
        }
        public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> expression, bool Tracked = false, CancellationToken ct = default)
        {
            if (Tracked)
                return await _context.Trainers.FirstOrDefaultAsync(expression, ct);

            return await _context.Trainers.AsNoTracking().FirstOrDefaultAsync(expression, ct);

        }

        public async Task<int> DeleteAsync(Trainer trainer, CancellationToken ct = default)
        {
            _context.Trainers.Remove(trainer);
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"Could not update {ex.Message}");
                return 0;
            }
        }
    }
}
