namespace Calendars
{
    public interface ICalendarRepository
    {
    Task<IReadOnlyList<CalendarWorkoutDto>> GetWorkoutsInPeriodAsync(Guid userId, DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken ct = default);    }
}