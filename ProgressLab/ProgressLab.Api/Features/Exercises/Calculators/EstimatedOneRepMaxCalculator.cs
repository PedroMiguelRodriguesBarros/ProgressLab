namespace Exercises
{
    public static class EstimatedOneRepMaxCalculator
    {
        private const int MaxRepetitions = 10;

        public static decimal? Calculate(int repetitions, decimal weight)
        {
            if (weight <= 0 ||
                repetitions < 1 ||
                repetitions > MaxRepetitions)
            {
                return null;
            }

            if (repetitions == 1)
            {
                return weight;
            }

            return weight * (1m + repetitions / 30m);
        }
    }
}