namespace Workouts
{
    public interface IWorkoutRepository
    {
        Task<Workout> AddAsync(Workout workout, CancellationToken ct = default);
        Task<Workout?> GetByIdAsync(Guid workoutId, Guid userId, CancellationToken ct = default);
        Task<IReadOnlyList<Workout>> GetAllAsync(int page, int pageSize, Guid userId, CancellationToken ct = default);
        Task UpdateAsync(Workout workout, CancellationToken ct = default);
        Task<bool> DeleteAsync(Workout workout, CancellationToken ct = default);
        Task<bool> ExistsAsync(Guid workoutId, Guid userId, CancellationToken ct = default);
        Task<Workout?> GetByIdForUpdateAsync(Guid workoutId, Guid userId, CancellationToken ct = default);
        Task<WorkoutExercise?> GetWorkoutExerciseByIdAsync(Guid workoutExerciseId, Guid userId, CancellationToken ct = default);
        Task UpdateExerciseOrderAsync(Workout workout, CancellationToken ct = default);
    }
}