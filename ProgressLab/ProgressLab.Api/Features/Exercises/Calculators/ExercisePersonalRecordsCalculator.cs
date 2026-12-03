namespace Exercises
{
    public class ExercisePersonalRecordsCalculator
    {
        private const int MaxRepetitionsForEstimatedOneRepMax = 10;
        public ExercisePersonalRecordsDto CalculatePersonalRecords(Exercise exercise)
        {
            var personalRecords = new ExercisePersonalRecordsDto
            {
                ExerciseId = exercise.ExerciseId,
                ExerciseName = exercise.Name,
                HeaviestSet = GetHeaviestSet(exercise),
                HighestVolumeSession = GetHighestVolumeSession(exercise),
                EstimatedOneRepMax = GetEstimatedOneRepMax(exercise)
            };

            return personalRecords;
        }

        private ExerciseSetRecordDto? GetHeaviestSet(Exercise exercise)
        {
            var heaviestSet = exercise.WorkoutExercises
                .SelectMany(session => session.Sets.Select(set => new
                {
                    Session = session,
                    Set = set
                }))
                .OrderByDescending(x => x.Set.Weight)
                .ThenByDescending(x => x.Session.Workout.Date)
                .ThenBy(x => x.Set.SetNumber)
                .FirstOrDefault();

            if (heaviestSet == null)
            {
                return null;
            }

            return new ExerciseSetRecordDto
            {
                SetNumber = heaviestSet.Set.SetNumber,
                Repetitions = heaviestSet.Set.Repetitions,
                Weight = heaviestSet.Set.Weight
            };
        }

        private ExerciseSessionVolumeRecordDto? GetHighestVolumeSession(Exercise exercise)
        {
            var highestVolumeSession = exercise.WorkoutExercises
                .Select(session => new
                {
                    Session = session,
                    Volume = session.Sets.Sum(set => set.Weight * set.Repetitions)
                })
                .OrderByDescending(x => x.Volume)
                .ThenByDescending(x => x.Session.Workout.Date)
                .FirstOrDefault();

            if (highestVolumeSession == null || highestVolumeSession.Volume <= 0)
            {
                return null;
            }

            return new ExerciseSessionVolumeRecordDto
            {
                WorkoutId = highestVolumeSession.Session.WorkoutId,
                WorkoutName = highestVolumeSession.Session.Workout.Name,
                WorkoutDate = highestVolumeSession.Session.Workout.Date,
                TotalSets = highestVolumeSession.Session.Sets.Count,
                TotalVolume = highestVolumeSession.Volume
            };
        }

        private ExerciseEstimatedOneRepMaxDto? GetEstimatedOneRepMax(Exercise exercise)
        {
            var bestSet = exercise.WorkoutExercises
                .SelectMany(session => session.Sets.Select(set => new
                {
                    Session = session,
                    Set = set
                }))
                .Where(x =>
                    x.Set.Weight > 0 &&
                    x.Set.Repetitions >= 1 &&
                    x.Set.Repetitions <= MaxRepetitionsForEstimatedOneRepMax)
                .Select(x => new
                {
                    x.Session,
                    x.Set,
                    EstimatedOneRepMax = x.Set.Repetitions == 1
                        ? x.Set.Weight
                        : x.Set.Weight * (1m + x.Set.Repetitions / 30m)
                })
                .OrderByDescending(x => x.EstimatedOneRepMax)
                .ThenByDescending(x => x.Session.Workout.Date)
                .ThenBy(x => x.Session.WorkoutId)
                .ThenBy(x => x.Set.SetNumber)
                .FirstOrDefault();

            if (bestSet == null)
                return null;

            return new ExerciseEstimatedOneRepMaxDto
            {
                WorkoutId = bestSet.Session.WorkoutId,
                WorkoutName = bestSet.Session.Workout.Name,
                WorkoutDate = bestSet.Session.Workout.Date,
                SetNumber = bestSet.Set.SetNumber,
                Repetitions = bestSet.Set.Repetitions,
                Weight = bestSet.Set.Weight,
                EstimatedOneRepMax = bestSet.EstimatedOneRepMax
            };
        }
    }
}