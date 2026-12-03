namespace AdventOfCode2026.Solutions.Day3
{
    internal class Position
    {
        public int Row { get; private set; }
        public int Col { get; private set; }

        public Position(int row, int col)
        {
            Row = row;
            Col = col;
        }

        public override string ToString()
        {
            return "(" + Row.ToString() + "," + Col.ToString() + ")";
        }

        public override bool Equals(object obj)
        {

            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            else
            {
                Position other = (Position)obj;
                return Row == other.Row && Col == other.Col;
            }
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }
    }
}
