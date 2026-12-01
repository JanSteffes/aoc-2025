using aoc_common.Interfaces;
using aoc_common.SolutionUtils;

namespace aoc_2026.Solutions;

public class Solution01 : ISolution
{
    public string RunPartA(string inputData)
    {
        var grouped = GetGroupedNumbers(inputData);
        var mostNumbers = grouped
            .OrderByDescending(x => x.Count)
            .Take(3)
            .Select(g => g.Number)
            .ToArray();
        var result = 1L;
        foreach (var number in mostNumbers)
        {
            result *= number;
        }
        return result.ToString();
    }

    public string RunPartB(string inputData)
    {
        var grouped = GetGroupedNumbers(inputData);
        var mostNumbers = grouped
            .OrderBy(x => x.Count)
            .Take(3)
            .Select(g => g.Number)
            .ToArray();
        var result = 1L;
        foreach (var number in mostNumbers)
        {
            result *= number;
        }
        return result.ToString();
    }

    private IEnumerable<(int Number, int Count)> GetGroupedNumbers(string inputData)
    {
        var lines = ParseUtils.ParseIntoLines(inputData);
        return lines.Select(int.Parse)
            .GroupBy(x => x)
            .Select(x => (Number: x.Key, Count: x.Count()));
    }
}