using SixLabors.ImageSharp;

namespace aoc_common.Structures
{
    public class TileRange
    {
        public int Y { get; init; }

        public int StartX { get; init; }

        public int EndX { get; init; }

        public bool Contains(Point point)
        {
            return point.Y == Y && point.X >= StartX && point.X <= EndX;
        }
    }
}
