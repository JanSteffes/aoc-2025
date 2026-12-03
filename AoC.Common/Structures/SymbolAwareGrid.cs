

using SixLabors.ImageSharp;

namespace aoc_common.Structures
{
    /// <summary>
    /// makes grid directly aware of specific chars to handle differently
    /// </summary>
    public class SymbolAwareGrid : Grid<char>
    {
        private Dictionary<char, HashSet<Point>> _charsToCarePositions;

        public SymbolAwareGrid(int rows, int columns, params char[] charsToCare) : base(rows, columns)
        {
            _charsToCarePositions = charsToCare.ToDictionary(c => c, c => new HashSet<Point>());
        }

        public override void SetEntryAt(int x, int y, char entry)
        {
            base.SetEntryAt(x, y, entry);
            if (_charsToCarePositions.ContainsKey(entry))
            {
                // seems wrong with x,y, but grid is build..different
                _charsToCarePositions[entry].Add(new Point(x, y));
            }
        }

        public HashSet<Point> GetPointsForChar(char c)
        {
            return _charsToCarePositions.TryGetValue(c, out var points) ? points : [];
        }

        public bool ContainsPointForChar(char c, Point p)
        {
            if (!_charsToCarePositions.ContainsKey(c))
            {
                return _charsToCarePositions[c].Contains(p);
            }
            return false;
        }

        public static SymbolAwareGrid FromLinesWithChars(char[][] lines, params char[] charsToCare)
        {
            var y = lines.Length;
            var x = lines[0].Length;
            var grid = new SymbolAwareGrid(x, y, charsToCare);
            var currentY = 0;
            while (currentY < y)
            {
                var currentX = 0;
                while (currentX < x)
                {
                    grid.SetEntryAt(currentX, currentY, lines[currentY][currentX]);
                    currentX++;
                }
                currentY++;
            }
            return grid;
        }
    }
}
