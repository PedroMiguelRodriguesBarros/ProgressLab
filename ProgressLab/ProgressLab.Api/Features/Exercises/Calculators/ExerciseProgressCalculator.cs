namespace Exercises
{
    public class ExerciseProgressCalculator
    {
        public IReadOnlyList<ExerciseProgressDto> CalculateExerciseProgress(
            ExerciseHistoryDto exerciseHistory)
        {
            return exerciseHistory.Sessions
                .Where(session => session.Sets.Count > 0)
                .Select(session => new ExerciseProgressDto
                {
                    WorkoutId = session.WorkoutId,
                    WorkoutName = session.WorkoutName,
                    WorkoutDate = session.WorkoutDate,

                    TotalVolume = session.Sets.Sum(
                        set => set.Weight * set.Repetitions),

                    HeaviestSet = session.Sets.Max(
                        set => set.Weight),

                    EstimatedOneRepMax = session.Sets
                        .Select(set => EstimatedOneRepMaxCalculator.Calculate(
                            set.Repetitions,
                            set.Weight))
                        .Max()
                })
                .OrderBy(progress => progress.WorkoutDate)
                .ThenBy(progress => progress.WorkoutId)
                .ToList();
        }
    }
}