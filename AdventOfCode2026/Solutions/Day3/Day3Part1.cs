using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026.Solutions.Day3
{
    internal class Day3Part1 : ISolution
    {
        public long Solve(string filePath)
        {
            List<List<Position>> treesPerRow = new();
            HashSet<Position> treePositions = new();
            int rowNum = 0;
            foreach (string line in File.ReadLines(filePath))
            {
                List<Position> positions = new();
                for (int colNum = 0; colNum < line.Length; colNum++)
                {
                    if (line[colNum] == '#')
                    {
                        Position pos = new(rowNum, colNum);
                        positions.Add(pos);
                        treePositions.Add(pos);
                    }
                }
                if (positions.Count > 0)
                    treesPerRow.Add(positions);
                rowNum++;
            }
            int squareCount = 0;
            foreach (List<Position> row in treesPerRow)
            {
                for (int i=0; i<row.Count; i++)
                {
                    Position pos1 = row[i];
                    for (int j=i+1; j<row.Count; j++)
                    {
                        Position pos2 = row[j];
                        int dist = pos2.Col - pos1.Col;
                        if (treePositions.Contains(new Position(pos1.Row + dist, pos1.Col)) && treePositions.Contains(new Position(pos2.Row + dist, pos2.Col)))
                            squareCount++;
                    }
                }
            }
            return squareCount;
        }
    }
}
