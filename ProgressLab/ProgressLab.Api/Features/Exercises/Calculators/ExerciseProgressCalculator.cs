namespace Exercises
{
    public class ExerciseProgressCalculator
    {
        public IReadOnlyList<ExerciseProgressDto> CalculateExerciseProgress(
            ExerciseHistoryDto exerciseHistory)
        {
            var progress = exerciseHistory.Sessions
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
                .OrderBy(p => p.WorkoutDate)
                .ThenBy(p => p.WorkoutId)
                .ToList();

            for (int i = 1; i < progress.Count; i++)
            {
                var previousSession = progress[i - 1];
                var currentSession = progress[i];

                currentSession.VolumeChangePercentage =
                    CalculateChangePercentage(
                        currentSession.TotalVolume,
                        previousSession.TotalVolume);

                currentSession.EstimatedOneRepMaxChangePercentage =
                    CalculateChangePercentage(
                        currentSession.EstimatedOneRepMax,
                        previousSession.EstimatedOneRepMax);
            }

            return progress;
        }

        private static decimal? CalculateChangePercentage(
            decimal current,
            decimal previous)
        {
            if (previous == 0)
            {
                return null;
            }

            var percentage = ((current - previous) / previous) * 100m;

            return decimal.Round(percentage, 2);
        }

        private static decimal? CalculateChangePercentage(
            decimal? current,
            decimal? previous)
        {
            if (!current.HasValue || !previous.HasValue)
            {
                return null;
            }

            return CalculateChangePercentage(
                current.Value,
                previous.Value);
        }
    }
}