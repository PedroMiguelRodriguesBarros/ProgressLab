namespace Dashboards
{
    public interface IDashboardRepository
    {
        Task<int> GetTotalWorkoutsAsync(Guid userId, CancellationToken ct = default);
        Task<int> GetWorkoutsInPeriodAsync(Guid userId, DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default);
        Task<decimal> GetTotalVolumeAsync(Guid userId, CancellationToken ct = default);
        Task<IReadOnlyList<DashboardWorkoutDto>> GetRecentWorkoutsAsync(Guid userId, int count, CancellationToken ct = default);
        Task<IReadOnlyList<DashboardExerciseDto>> GetMostPerformedExercisesAsync(Guid userId, int count, CancellationToken ct = default);
    }
}