namespace Dashboards
{
    public class DashboardDto
    {
        public int TotalWorkouts { get; set; }
        public int WorkoutsThisMonth { get; set; }
        public decimal TotalVolume { get; set; }
        public List<DashboardWorkoutDto> RecentWorkouts { get; set; } = new();
        public List<DashboardExerciseDto> MostPerformedExercises { get; set; } = new();
    }
}