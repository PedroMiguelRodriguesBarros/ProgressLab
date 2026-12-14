namespace Dashboards
{
    public class DashboardService
    {
        private readonly IDashboardRepository _repo;
        private const int RecentWorkoutsCount = 5;
        private const int MostPerformedExercisesCount = 5;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _repo = dashboardRepository;
        }

        public async Task<DashboardDto> GetDashboardDataAsync(Guid userId, CancellationToken ct = default)
        {
            var now = DateTimeOffset.UtcNow;

            var startOfMonth = new DateTimeOffset(
                now.Year,
                now.Month,
                1,
                0,
                0,
                0,
                TimeSpan.Zero);
            
            var startOfNextMonth = startOfMonth.AddMonths(1);

            var totalWorkouts = await _repo.GetTotalWorkoutsAsync(userId, ct);

            var workoutsThisMonth = await _repo.GetWorkoutsInPeriodAsync(userId, startOfMonth, startOfNextMonth, ct);

            var totalVolume = await _repo.GetTotalVolumeAsync(userId, ct);

            var recentWorkouts = await _repo.GetRecentWorkoutsAsync(userId, RecentWorkoutsCount, ct);

            var mostPerformedExercises = await _repo.GetMostPerformedExercisesAsync(userId, MostPerformedExercisesCount, ct);


            return new DashboardDto
            {
                TotalWorkouts = totalWorkouts,
                WorkoutsThisMonth = workoutsThisMonth,
                TotalVolume = totalVolume,
                RecentWorkouts = recentWorkouts.ToList(),
                MostPerformedExercises = mostPerformedExercises.ToList()
            };

        }
    }
}