namespace WorkoutTemplates
{
    public class UpdateWorkoutTemplateExerciseDto
    {
        public Guid ExerciseId { get; set; }
        public int Order { get; set; }
        public List<UpdateWorkoutTemplateSetDto> Sets { get; set; } = new();
    }
}