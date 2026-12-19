namespace WorkoutTemplates
{
    public class WorkoutTemplateExerciseDto
    {
        public Guid WorkoutTemplateExerciseId { get; set; }
        public Guid ExerciseId { get; set; }
        public string ExerciseName { get; set; } = string.Empty;
        public int Order { get; set; }
        public List<WorkoutTemplateSetDto> Sets { get; set; } = new();
    }
}