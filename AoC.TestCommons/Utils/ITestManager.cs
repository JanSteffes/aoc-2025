namespace AoC.TestCommons.Utils
{
    public interface ITestManager
    {
        List<TestCase> Parse(int dayNumber);
        int[] GetAvailableTests();
    }
}
