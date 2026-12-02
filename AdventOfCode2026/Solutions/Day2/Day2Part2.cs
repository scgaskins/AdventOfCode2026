using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Solutions.Day2
{
    internal class Day2Part2 : ISolution
    {
        private static readonly Dictionary<char, int> positions = new() { { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 } };

        public long Solve(string filePath)
        {
            long totalDist = 0;
            Dictionary<char, int> wayPointCounts = new() { { 'r', 0 }, { 'o', 0 }, { 'y', 0 }, { 'g', 0 }, { 'b', 0 }, { 'v', 0 } };
            foreach (char wayPoint in File.ReadAllText(filePath))
            {
                if (wayPointCounts.ContainsKey(wayPoint))
                    wayPointCounts[wayPoint] += 1;
            }
            char lastWayPoint = 'r';
            foreach (char c in "rvbgyo")
            {
                if (wayPointCounts[c] > 0)
                {
                    int distToLast = positions[c] - positions[lastWayPoint];
                    if (distToLast <= 0)
                        distToLast += 6;
                    totalDist += distToLast;
                    totalDist += (wayPointCounts[c] - 1) * 6;
                    lastWayPoint = c;
                }
            }
            return totalDist;
        }
    }
}
