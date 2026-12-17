namespace Calendars
{
    public class CalendarDayDto
    {
        public DateOnly Date { get; set; }
        public int WorkoutCount { get; set; }
        public List<CalendarWorkoutDto> Workouts { get; set; } = new();
    }
}