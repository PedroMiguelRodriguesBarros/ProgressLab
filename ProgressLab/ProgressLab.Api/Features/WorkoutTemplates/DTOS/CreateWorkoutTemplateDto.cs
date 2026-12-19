namespace WorkoutTemplates
{
    public class CreateWorkoutTemplateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<CreateWorkoutTemplateExerciseDto> Exercises { get; set; } = new();
    }
}