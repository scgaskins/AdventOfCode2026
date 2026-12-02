using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Solutions.Day1
{
    internal class Day1Part1 : ISolution
    {
        public long Solve(string filePath)
        {
            Dictionary<int, int> counts = new();
            foreach (int i in File.ReadLines(filePath).Select(int.Parse))
            {
                counts[i] = counts.GetValueOrDefault(i, 0) + 1;
            }
            PriorityQueue<int, int> q = new();
            foreach (int i in counts.Keys)
                q.Enqueue(i, -counts[i]);  // largest counts have lowest priority
            return q.Dequeue() * q.Dequeue() * q.Dequeue();
        }
    }
}
