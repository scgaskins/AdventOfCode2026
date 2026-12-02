namespace AdventOfCode2026.Solutions.Day2
{
    internal class Day2Part1 : ISolution
    {
        private static readonly Dictionary<char, int> positions = new() { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, {'g', 3 }, { 'b', 4 }, { 'v', 5} };

        public long Solve(string filePath)
        {
            long totalDist = 0;
            int currentPos = 0;
            foreach (char wayPoint in File.ReadAllText(filePath))
            {
                if (positions.ContainsKey(wayPoint))
                {
                    int nextPos = positions[wayPoint];
                    int distMoved = nextPos - currentPos;
                    if (distMoved <= 0)
                        distMoved += 6;
                    totalDist += distMoved;
                    currentPos = nextPos;
                }
            }
            return totalDist;
        }
    }
}
