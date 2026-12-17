namespace Calendars
{
    public class CalendarWorkoutDto
    {
        public Guid WorkoutId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTimeOffset Date { get; set; }
        public int ExercisesCount { get; set; }
        public decimal TotalVolume { get; set; }
    }
}