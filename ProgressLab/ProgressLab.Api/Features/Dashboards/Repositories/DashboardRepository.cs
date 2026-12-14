using Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Dashboards
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly ProgressLabDbContext _dbContext;
        public DashboardRepository(ProgressLabDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> GetTotalWorkoutsAsync(Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.Workouts.CountAsync(w => w.UserId == userId, ct);
        }

        public async Task<int> GetWorkoutsInPeriodAsync(Guid userId, DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default)
        {
            return await _dbContext.Workouts.CountAsync(w => w.UserId == userId && w.Date >= from && w.Date <= to, ct);
        }

        public async Task<decimal> GetTotalVolumeAsync(Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.Workouts
                .Where(w => w.UserId == userId)
                .SelectMany(w => w.WorkoutExercises)
                .SelectMany(we => we.Sets)
                .SumAsync(s => s.Weight * s.Repetitions, ct);
        }

        public async Task<IReadOnlyList<DashboardWorkoutDto>> GetRecentWorkoutsAsync(Guid userId, int count, CancellationToken ct = default)
        {
            ValidateCount(count);

            return await _dbContext.Workouts
                .AsNoTracking()
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.Date)
                .Take(count)
                .Select(w => new DashboardWorkoutDto
                {
                    WorkoutId = w.WorkoutId,
                    Name = w.Name,
                    Date = w.Date,
                    ExerciseCount = w.WorkoutExercises.Count(),
                    TotalVolume = w.WorkoutExercises.Sum(e => e.Sets.Sum(s => s.Weight * s.Repetitions))
                })
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<DashboardExerciseDto>> GetMostPerformedExercisesAsync(Guid userId, int count, CancellationToken ct = default)
        {
            ValidateCount(count);

            return await _dbContext.Exercises
                .AsNoTracking()
                .Where(e => e.WorkoutExercises.Any(we => we.Workout.UserId == userId))
                .Select(e => new DashboardExerciseDto
                {
                    ExerciseId = e.ExerciseId,
                    Name = e.Name,

                    TimesPerformed = e.WorkoutExercises.Count(
                        we => we.Workout.UserId == userId),

                    LastPerformedAt = e.WorkoutExercises
                        .Where(we => we.Workout.UserId == userId)
                        .Max(we => (DateTimeOffset?)we.Workout.Date),

                    TotalVolume = e.WorkoutExercises
                        .Where(we => we.Workout.UserId == userId)
                        .SelectMany(we => we.Sets)
                        .Sum(s => s.Weight * s.Repetitions)
                })
                .OrderByDescending(e => e.TimesPerformed)
                .ThenBy(e => e.Name)
                .Take(count)
                .ToListAsync(ct);
        }

        private static void ValidateCount(int count)
        {
            if (count < 1 || count > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(count),
                    "Count must be between 1 and 100.");
            }
        }
    }
}