namespace Application.Helpers
{
    public static class LevelHelper
    {
        // XP required to reach each level (index = level number, index 0/1 unused)
        private static readonly int[] _thresholds = { 0, 0, 500, 1500, 3000, 5000, 8000, 12000 };
        public const int MaxLevel = 7;

        public static int ComputeLevel(int totalXp)
        {
            for (int level = MaxLevel; level >= 2; level--)
            {
                if (totalXp >= _thresholds[level])
                    return level;
            }
            return 1;
        }
    }
}
