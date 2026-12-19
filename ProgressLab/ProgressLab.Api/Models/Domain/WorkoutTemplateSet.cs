namespace WorkoutTemplates
{
    public class WorkoutTemplateSet
    {
        public Guid WorkoutTemplateSetId { get; set; }
        public Guid WorkoutTemplateExerciseId { get; set; }
        public WorkoutTemplateExercise? WorkoutTemplateExercise { get; set; }
        public int SetNumber { get; set; }
        public int? TargetRepetitions { get; set; }

        public WorkoutTemplateSet(Guid workoutTemplateExerciseId, int setNumber, int? targetRepetitions = null)
        {
            WorkoutTemplateSetId = Guid.NewGuid();
            WorkoutTemplateExerciseId = workoutTemplateExerciseId;
            SetNumber = setNumber;
            TargetRepetitions = targetRepetitions;
        }
    }
}