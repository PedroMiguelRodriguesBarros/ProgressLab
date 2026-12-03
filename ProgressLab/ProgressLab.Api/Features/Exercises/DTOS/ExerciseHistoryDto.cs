namespace Exercises
{
    public class ExerciseHistoryDto
    {
        public Guid ExerciseId { get; set; }

        public string ExerciseName { get; set; } = string.Empty;

        public List<ExerciseHistorySessionDto> Sessions { get; set; } = new();
    }
}