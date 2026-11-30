using aoc_common.Classes;

namespace aoc_common.Interfaces;

public interface IRunner
{
    ExecutionResult Run(ISolution solution, int dayNumber, Part part, string input);
}
