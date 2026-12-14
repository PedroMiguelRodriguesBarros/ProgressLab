namespace Dashboards
{
    public class DashboardExerciseDto
    {
        public Guid ExerciseId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TimesPerformed { get; set; }
        public DateTimeOffset? LastPerformedAt { get; set; }
        public decimal TotalVolume { get; set; }
    }

}