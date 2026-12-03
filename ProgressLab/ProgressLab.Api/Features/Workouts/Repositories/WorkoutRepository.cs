using Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Workouts
{
    public class WorkoutRepository : IWorkoutRepository
    {
        private readonly ProgressLabDbContext _dbContext;

        public WorkoutRepository(ProgressLabDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private IQueryable<Workout> QueryWithRelations(Guid userId)
        {
            return _dbContext.Workouts
                .Where(w => w.UserId == userId)
                .Include(w => w.WorkoutExercises)
                    .ThenInclude(we => we.Exercise)
                .Include(w => w.WorkoutExercises)
                    .ThenInclude(we => we.Sets)
                .AsSplitQuery();
        }

        public async Task<Workout> AddAsync(Workout workout, CancellationToken ct = default)
        {
            _dbContext.Workouts.Add(workout);
            await _dbContext.SaveChangesAsync(ct);

            return workout;
        }

        public async Task<Workout?> GetByIdAsync(Guid workoutId, Guid userId, CancellationToken ct = default)
        {
            return await QueryWithRelations(userId)
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.WorkoutId == workoutId, ct);
        }

        public async Task<Workout?> GetByIdForUpdateAsync(Guid workoutId, Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.Workouts
                .Where(w => w.UserId == userId)
                .Include(w => w.WorkoutExercises)
                .FirstOrDefaultAsync(w => w.WorkoutId == workoutId, ct);
        }

        public async Task<WorkoutExercise?> GetWorkoutExerciseByIdAsync(Guid workoutExerciseId, Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.WorkoutExercises
                .Include(we => we.Sets)
                .FirstOrDefaultAsync(
                    we => we.WorkoutExerciseId == workoutExerciseId &&
                          _dbContext.Workouts.Any(
                              w => w.WorkoutId == we.WorkoutId &&
                                   w.UserId == userId
                          ),
                    ct
                );
        }

        public async Task<IReadOnlyList<Workout>> GetAllAsync(int page, int pageSize, Guid userId, CancellationToken ct = default)
        {
            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page));

            if (pageSize < 1 || pageSize > 100)
                throw new ArgumentOutOfRangeException(nameof(pageSize));

            return await QueryWithRelations(userId)
                .AsNoTracking()
                .OrderByDescending(w => w.Date)
                .ThenBy(w => w.WorkoutId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
        }

        public async Task UpdateAsync(Workout workout, CancellationToken ct = default)
        {
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<bool> DeleteAsync(Workout workout, CancellationToken ct = default)
        {
            _dbContext.Workouts.Remove(workout);

            var affectedRows = await _dbContext.SaveChangesAsync(ct);

            return affectedRows > 0;
        }

        public async Task<bool> ExistsAsync(Guid workoutId, Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.Workouts
                .AnyAsync(
                    w => w.WorkoutId == workoutId &&
                         w.UserId == userId,
                    ct
                );
        }

        public async Task UpdateExerciseOrderAsync(Workout workout, CancellationToken ct = default)
        {
            var orderedExercises = workout.WorkoutExercises
                .OrderBy(we => we.Order)
                .ToList();

            await using var transaction =
                await _dbContext.Database.BeginTransactionAsync(ct);

            try
            {
                // Phase 1: Assign temporary unique positions
                for (int i = 0; i < orderedExercises.Count; i++)
                {
                    orderedExercises[i].Order = -(i + 1);
                }

                await _dbContext.SaveChangesAsync(ct);

                // Phase 2: Assign the final positions
                for (int i = 0; i < orderedExercises.Count; i++)
                {
                    orderedExercises[i].Order = i + 1;
                }

                await _dbContext.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }
    }
}