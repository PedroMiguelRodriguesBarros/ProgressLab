namespace Calendars
{
    public class CalendarDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int TotalWorkouts { get; set; }
        public List<CalendarDayDto> Days { get; set; } = new();
    }
}