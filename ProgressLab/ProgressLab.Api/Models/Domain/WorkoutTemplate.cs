namespace WorkoutTemplates
{
    public class WorkoutTemplate
    {
        public Guid WorkoutTemplateId { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<WorkoutTemplateExercise> Exercises { get; set; } = new();

        public WorkoutTemplate(string name, Guid userId, string? description = null)
        {
            WorkoutTemplateId = Guid.NewGuid();
            Name = name;
            UserId = userId;
            Description = description;
        }
    }
}