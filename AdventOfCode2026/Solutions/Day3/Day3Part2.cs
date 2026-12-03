namespace AdventOfCode2026.Solutions.Day3
{
    internal class Day3Part2 : ISolution
    {
        public long Solve(string filePath)
        {
            HashSet<Position> treePositions = new();
            int rowNum = 0;
            foreach (string line in File.ReadLines(filePath))
            {
                for (int colNum = 0; colNum < line.Length; colNum++)
                {
                    if (line[colNum] == '#')
                    {
                        Position pos = new(rowNum, colNum);
                        treePositions.Add(pos);
                    }
                }
                rowNum++;
            }
            int squareCount = 0;
            foreach (Position pos1 in treePositions)
            {
                foreach (Position pos2 in treePositions)
                {
                    if (pos2.Row >= pos1.Row && pos2.Col > pos1.Col)
                    {
                        int colDist = pos2.Col - pos1.Col;
                        int rowDist = pos2.Row - pos1.Row;
                        Position pos3 = new Position(pos1.Row + colDist, pos1.Col - rowDist);
                        Position pos4 = new Position(pos2.Row + colDist, pos2.Col - rowDist);
                        if (treePositions.Contains(pos3) && treePositions.Contains(pos4))
                            squareCount++;
                    }
                }
            }
            return squareCount;
        }
    }
}
