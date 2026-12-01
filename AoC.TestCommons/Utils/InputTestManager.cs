namespace AoC.TestCommons.Utils
{
    public class InputTestManager : ITestManager
    {
        private readonly IMyLogger logger;
        private readonly string _year;

        public InputTestManager(IMyLogger logger, string year)
        {
            this.logger = logger;
            this._year = year;
        }

        public int[] GetAvailableTests()
        {
            return [];
        }

        public List<TestCase> Parse(int dayNumber)
        {
            var input = ReadInputFile(dayNumber);
            return [new TestCase { Input = input }];
        }

        private string ReadInputFile(int dayNumber)
        {
            string? basePath = FileUtils.FindProjectFolder();
            if (string.IsNullOrEmpty(basePath))
            {
                logger.Log("Input folder not found", LogSeverity.Error);
                return string.Empty;
            }

            basePath = basePath.Replace($"aoc-{_year}.Tests", "src");
            string filePath = Path.Combine(basePath, "Inputs", $"input-{dayNumber.ToString().PadLeft(2, '0')}.txt");

            if (!File.Exists(filePath))
            {
                logger.Log("Input file not found", LogSeverity.Error);
                return string.Empty;
            }

            return File.ReadAllText(filePath);
        }
    }
}