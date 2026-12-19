namespace WorkoutTemplates
{
    public class CreateWorkoutTemplateDtoToEntityMapper
        : IMapperWithContext<CreateWorkoutTemplateDto, WorkoutTemplate, Guid>
    {
        private readonly IMapperWithContext<CreateWorkoutTemplateExerciseDto, WorkoutTemplateExercise, Guid> _exerciseMapper;

        public CreateWorkoutTemplateDtoToEntityMapper(
            IMapperWithContext<CreateWorkoutTemplateExerciseDto, WorkoutTemplateExercise, Guid> exerciseMapper)
        {
            _exerciseMapper = exerciseMapper;
        }

        public WorkoutTemplate Map(CreateWorkoutTemplateDto src, Guid userId)
        {
            var template = new WorkoutTemplate(
                src.Name.Trim(),
                userId,
                src.Description?.Trim()
            );

            template.Exercises = src.Exercises
                .Select(e => _exerciseMapper.Map(e, template.WorkoutTemplateId))
                .ToList();

            return template;
        }
    }
}