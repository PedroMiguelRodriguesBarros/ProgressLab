namespace Exercises
{
    public class ExercisePersonalRecordsDto
    {
        public Guid ExerciseId { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public ExerciseSetRecordDto? HeaviestSet { get; set; }
        public ExerciseSessionVolumeRecordDto? HighestVolumeSession { get; set; }
        public ExerciseEstimatedOneRepMaxDto? EstimatedOneRepMax { get; set; }

    }
}