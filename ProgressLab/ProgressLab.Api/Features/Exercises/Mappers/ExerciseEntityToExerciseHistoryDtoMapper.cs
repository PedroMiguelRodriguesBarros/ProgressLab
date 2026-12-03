namespace Exercises
{
    public class ExerciseEntityToExerciseHistoryDtoMapper : IMapper<Exercise, ExerciseHistoryDto>
    {
        public ExerciseHistoryDto Map(Exercise src)
        {
            var exerciseHistoryDto = new ExerciseHistoryDto
            {
                ExerciseId = src.ExerciseId,
                ExerciseName = src.Name,

                Sessions = src.WorkoutExercises
                    .OrderByDescending(session => session.Workout.Date)
                    .ThenBy(session => session.WorkoutId)
                    .Select(session => new ExerciseHistorySessionDto
                    {
                        WorkoutId = session.WorkoutId,
                        WorkoutName = session.Workout.Name,
                        WorkoutDate = session.Workout.Date,

                        Sets = session.Sets
                            .OrderBy(set => set.SetNumber)
                            .ThenBy(set => set.SetId)
                            .Select(set => new ExerciseHistorySetDto
                            {
                                SetNumber = set.SetNumber,
                                Repetitions = set.Repetitions,
                                Weight = set.Weight
                            })
                            .ToList()
                    })
                    .ToList()
                };

            return exerciseHistoryDto;
        }
    }
}