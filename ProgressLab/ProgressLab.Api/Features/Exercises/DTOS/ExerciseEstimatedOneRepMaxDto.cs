namespace Exercises
{
    public class ExerciseEstimatedOneRepMaxDto
    {
        public Guid WorkoutId { get; set; }

        public string WorkoutName { get; set; } = string.Empty;

        public DateTimeOffset WorkoutDate { get; set; }

        public int SetNumber { get; set; }

        public int Repetitions { get; set; }

        public decimal Weight { get; set; }

        public decimal EstimatedOneRepMax { get; set; }
    }
}