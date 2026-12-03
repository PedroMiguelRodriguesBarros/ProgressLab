namespace Exercises
{
    public class ExerciseSessionVolumeRecordDto
    {
        public Guid WorkoutId { get; set; }
        public string WorkoutName { get; set; } = string.Empty;
        public DateTimeOffset WorkoutDate { get; set; }
        public int TotalSets { get; set; }
        public decimal TotalVolume { get; set; }
    }
}