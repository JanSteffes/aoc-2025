using aoc_common.Interfaces;
using aoc_common.SolutionUtils;
using aoc_common.StructureExtensions.Grid;
using aoc_common.Structures;
using SixLabors.ImageSharp;

namespace aoc_2026.Solutions
{
    public class Solution03 : ISolution
    {
        private const char tree = '#';

        public string RunPartA(string inputData)
        {
            return CountSquares(inputData, (tree, t) => t.Y == tree.Y);
        }
        public string RunPartB(string inputData)
        {
            return CountSquares(inputData, (tree, t) => t.Y >= tree.Y);
        }

        private string CountSquares(string inputData, Func<Point, Point, bool> yPredicate)
        {
            var input = ParseUtils.ParseIntoLines(inputData).Select(s => s.Select(c => c).ToArray()).ToArray();
            var myGrid = SymbolAwareGrid.FromLinesWithChars(input, '#');
            var trees = myGrid.GetPointsForChar(tree);
            PrintTreeMap(myGrid, trees);
            var squarePoints = new HashSet<Point>();
            var squaresCount = CountSquaresByTrees(trees, squarePoints, yPredicate);
            PrintSquarePoints(myGrid, squarePoints);
            return squaresCount.ToString();
        }

        private void PrintTreeMap(SymbolAwareGrid myGrid, HashSet<Point> trees)
        {
            var colorsDict = trees.ToDictionary(d => d, d => ConsoleColor.Green);
            myGrid.PrintColoredPointsMap(colorsDict);
        }

        private static long CountSquaresByTrees(HashSet<Point> trees, HashSet<Point> squarePoints, Func<Point, Point, bool> yPredicate)
        {
            var squaresCount = 0L;
            foreach (var tree in trees)
            {
                squaresCount += CountQuaresForTree(trees, squarePoints, yPredicate, tree);
            }
            return squaresCount;
        }

        private static long CountQuaresForTree(HashSet<Point> trees, HashSet<Point> squarePoints, Func<Point, Point, bool> yPredicate, Point tree)
        {
            var squaresForTree = 0L;
            // start at first tree t1 = x1/y1, check next tree in t2 = x2/y1 with x2 > x1 and same y
            var tressWithHigherX = trees
                .Where(t => t.X > tree.X && yPredicate(tree, t))
                .ToArray();
            foreach (var treeWithHigherX in tressWithHigherX)
            {
                // calculate Δx = x2-x1 and Δy = y2-y1
                var deltaX = treeWithHigherX.X - tree.X;
                var deltaY = treeWithHigherX.Y - tree.Y;
                // t3 = x1-Δy/y1+Δx
                var t3 = new Point(tree.X - deltaY, tree.Y + deltaX);
                if (trees.Contains(t3))
                {
                    // t4 = t3x+Δx/t3y+Δy
                    var t4 = new Point(t3.X + deltaX, t3.Y + deltaY);
                    if (trees.Contains(t4))
                    {
                        squarePoints.Add(tree);
                        squarePoints.Add(treeWithHigherX);
                        squarePoints.Add(t3);
                        squarePoints.Add(t4);
                        squaresForTree++;
                    }
                }
            }
            return squaresForTree;
        }

        private void PrintSquarePoints(SymbolAwareGrid myGrid, HashSet<Point> squarePoints)
        {
            var colorsDict = squarePoints.ToDictionary(d => d, d => ConsoleColor.Red);
            myGrid.PrintColoredPointsMap(colorsDict);
        }

    }
}