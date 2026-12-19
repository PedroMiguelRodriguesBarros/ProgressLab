using Exercises;

namespace WorkoutTemplates
{
    public class WorkoutTemplateExercise
    {
        public Guid WorkoutTemplateExerciseId { get; set; }
        public Guid WorkoutTemplateId { get; set; }
        public WorkoutTemplate? WorkoutTemplate { get; set; } 
        public Guid ExerciseId { get; set; }
        public Exercise? Exercise { get; set; }
        public int Order { get; set; }
        public List<WorkoutTemplateSet> Sets { get; set; } = new();

        public WorkoutTemplateExercise(Guid workoutTemplateId, Guid exerciseId, int order)
        {
            WorkoutTemplateExerciseId = Guid.NewGuid();
            WorkoutTemplateId = workoutTemplateId;
            ExerciseId = exerciseId;
            Order = order;
        }
    }
}