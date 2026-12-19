namespace WorkoutTemplates
{
    public class CreateWorkoutTemplateSetDtoToEntityMapper : IMapperWithContext<CreateWorkoutTemplateSetDto, WorkoutTemplateSet, Guid>
    {
        public WorkoutTemplateSet Map(CreateWorkoutTemplateSetDto src, Guid workoutTemplateExerciseId)
        {
            return new WorkoutTemplateSet(
                workoutTemplateExerciseId,
                src.SetNumber,
                src.TargetRepetitions
            );
        }
    }
}