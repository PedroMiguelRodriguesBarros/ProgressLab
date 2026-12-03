namespace Exercises
{
    public class ExerciseHistorySessionDto
    {
        public Guid WorkoutId { get; set; }
        public string WorkoutName { get; set; } = string.Empty;
        public DateTimeOffset WorkoutDate { get; set; }
        public List<ExerciseHistorySetDto> Sets { get; set; } = new();
    }
}