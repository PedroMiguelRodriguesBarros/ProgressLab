namespace Dashboards
{
    public class DashboardWorkoutDto
    {
        public Guid WorkoutId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTimeOffset Date { get; set; }
        public int ExerciseCount { get; set; }
        public decimal TotalVolume { get; set; }
    }
}