using Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Calendars
{
    public class CalendarRepository : ICalendarRepository
    {
        private readonly ProgressLabDbContext _dbContext;
        public CalendarRepository(ProgressLabDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyList<CalendarWorkoutDto>> GetWorkoutsInPeriodAsync(Guid userId, DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken ct = default)
        {
            var workouts = await _dbContext.Workouts
                .Where(w => w.UserId == userId && w.Date >= fromUtc && w.Date <= toUtc)
                .OrderBy(w => w.Date)
                .ThenBy(w => w.WorkoutId)
                .Select(w => new CalendarWorkoutDto
                {
                    WorkoutId = w.WorkoutId,  
                    Name = w.Name,
                    Date = w.Date,
                    ExercisesCount = w.WorkoutExercises.Count,
                    TotalVolume = w.WorkoutExercises.SelectMany(we => we.Sets).Sum(s => s.Weight * s.Repetitions)
                })
                .ToListAsync(ct);

            return workouts;
        }

    }
}