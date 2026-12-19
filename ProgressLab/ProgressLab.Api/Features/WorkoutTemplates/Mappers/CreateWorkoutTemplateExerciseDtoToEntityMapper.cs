namespace WorkoutTemplates
{
    public class CreateWorkoutTemplateExerciseDtoToEntityMapper
        : IMapperWithContext<CreateWorkoutTemplateExerciseDto, WorkoutTemplateExercise, Guid>
    {
        private readonly IMapperWithContext<CreateWorkoutTemplateSetDto, WorkoutTemplateSet, Guid> _setMapper;

        public CreateWorkoutTemplateExerciseDtoToEntityMapper(
            IMapperWithContext<CreateWorkoutTemplateSetDto, WorkoutTemplateSet, Guid> setMapper)
        {
            _setMapper = setMapper;
        }

        public WorkoutTemplateExercise Map(
            CreateWorkoutTemplateExerciseDto src,
            Guid workoutTemplateId)
        {
            var templateExercise = new WorkoutTemplateExercise(
                workoutTemplateId,
                src.ExerciseId,
                src.Order
            );

            templateExercise.Sets = src.Sets
                .Select(s => _setMapper.Map(s, templateExercise.WorkoutTemplateExerciseId))
                .ToList();

            return templateExercise;
        }
    }
}