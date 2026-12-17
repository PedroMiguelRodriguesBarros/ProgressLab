namespace Calendars
{
    public class CalendarService
    {
        private readonly ICalendarRepository _calendarRepository;

        public CalendarService(ICalendarRepository calendarRepository)
        {
            _calendarRepository = calendarRepository;
        }

        public async Task<CalendarDto> GetCalendarDataAsync(Guid userId, int year, int month, string timeZoneId, CancellationToken ct)
        {
            if (month < 1 || month > 12)
            {
                throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");
            }

            var timeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

            var localStart = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Unspecified);

            var localEnd = localStart.AddMonths(1);
            
            var fromUtc = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localStart, timeZone));

            var toUtc = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localEnd, timeZone));
            
            var workouts = await _calendarRepository.GetWorkoutsInPeriodAsync(userId, fromUtc, toUtc, ct);

            var localWorkouts = workouts
                .Select(w => new CalendarWorkoutDto
                {
                    WorkoutId = w.WorkoutId,
                    Name = w.Name,
                    Date = TimeZoneInfo.ConvertTime(w.Date, timeZone),
                    ExercisesCount = w.ExercisesCount,
                    TotalVolume = w.TotalVolume
                })
                .ToList();

            var workoutsByDate = localWorkouts
                .GroupBy(w => DateOnly.FromDateTime(w.Date.DateTime))
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(w => w.Date).ToList());

            var days = Enumerable.Range(1, DateTime.DaysInMonth(year, month))
                .Select(day =>
                {
                    var date = new DateOnly(year, month, day);

                    var dayWorkouts = workoutsByDate.TryGetValue(date, out var matches)
                        ? matches
                        : new List<CalendarWorkoutDto>();

                    return new CalendarDayDto
                    {
                        Date = date,
                        WorkoutCount = dayWorkouts.Count,
                        Workouts = dayWorkouts
                    };
                })
                .ToList();

            return new CalendarDto
            {
                Year = year,
                Month = month,
                TotalWorkouts = localWorkouts.Count,
                Days = days
            };
        }
    }
}   
