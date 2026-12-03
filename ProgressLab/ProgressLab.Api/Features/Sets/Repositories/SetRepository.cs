using Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Sets
{
    public class SetRepository : ISetRepository
    {
        private readonly ProgressLabDbContext _dbContext;

        public SetRepository(ProgressLabDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private IQueryable<Set> QueryForUser(Guid userId)
        {
            return _dbContext.Sets
                .Where(s => _dbContext.WorkoutExercises.Any(
                    we => we.WorkoutExerciseId == s.WorkoutExerciseId &&
                          _dbContext.Workouts.Any(
                              w => w.WorkoutId == we.WorkoutId &&
                                   w.UserId == userId
                          )
                ));
        }

        public async Task<Set> AddAsync(Set set, CancellationToken ct = default)
        {
            _dbContext.Sets.Add(set);
            await _dbContext.SaveChangesAsync(ct);

            return set;
        }

        public async Task<Set?> GetByIdAsync(Guid setId, Guid userId, CancellationToken ct = default)
        {
            return await QueryForUser(userId)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SetId == setId, ct);
        }

        public async Task<Set?> GetByIdForUpdateAsync(Guid setId, Guid userId, CancellationToken ct = default)
        {
            return await QueryForUser(userId)
                .FirstOrDefaultAsync(s => s.SetId == setId, ct);
        }

        public async Task<IReadOnlyList<Set>> GetAllAsync(int page, int pageSize, Guid userId, CancellationToken ct = default)
        {
            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page));

            if (pageSize < 1 || pageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(pageSize));

            return await QueryForUser(userId)
                .AsNoTracking()
                .OrderBy(s => s.SetNumber)
                .ThenBy(s => s.SetId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public async Task UpdateAsync(Set set, CancellationToken ct = default)
        {
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> DeleteAsync(Set set, CancellationToken ct = default)
        {
            _dbContext.Sets.Remove(set);

            var affectedRows = await _dbContext.SaveChangesAsync(ct);

            return affectedRows > 0;
        }
    }
}