namespace WorkoutTemplates
{
    public class CreateWorkoutTemplateExerciseDto
    {
        public Guid ExerciseId { get; set; }
        public int Order { get; set; }
        public List<CreateWorkoutTemplateSetDto> Sets { get; set; } = new();
    }
}