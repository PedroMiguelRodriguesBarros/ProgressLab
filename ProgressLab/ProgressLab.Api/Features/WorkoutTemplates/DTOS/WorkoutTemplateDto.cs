namespace WorkoutTemplates
{
    public class WorkoutTemplateDto
    {
        public Guid WorkoutTemplateId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<WorkoutTemplateExerciseDto> Exercises { get; set; } = new();
    }
}