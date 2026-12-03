namespace Exercises
{
    public class ExerciseProgressDto
    {
        public Guid WorkoutId { get; set; }
        public string WorkoutName { get; set; } = string.Empty;
        public DateTimeOffset WorkoutDate { get; set; }
        public decimal TotalVolume { get; set; }
        public decimal HeaviestSet { get; set; }
        public decimal? EstimatedOneRepMax { get; set; }
        public decimal? VolumeChangePercentage { get; set; }
        public decimal? EstimatedOneRepMaxChangePercentage { get; set; }
    }
}