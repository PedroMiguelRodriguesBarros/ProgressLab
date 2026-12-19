namespace WorkoutTemplates
{
    public class UpdateWorkoutTemplateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<UpdateWorkoutTemplateExerciseDto> Exercises { get; set; } = new();
    }
}