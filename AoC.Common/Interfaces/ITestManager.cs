using aoc_common.Classes;

namespace aoc_common.Interfaces;

public interface ITestManager
{
    List<TestCase> Parse(int dayNumber);
    int[] GetAvailableTests();
}
