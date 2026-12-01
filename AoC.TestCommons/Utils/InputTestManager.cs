namespace AoC.TestCommons.Utils
{
    public class InputTestManager : ITestManager
    {
        private readonly IMyLogger logger;
        private readonly string inputsDirectory;

        public InputTestManager(IMyLogger logger, string inputsDirectory)
        {
            this.logger = logger;
            ArgumentException.ThrowIfNullOrWhiteSpace(inputsDirectory);
            this.inputsDirectory = Path.GetFullPath(inputsDirectory);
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
            string filePath = Path.Combine(this.inputsDirectory, $"input-{dayNumber:00}.txt");

            if (!File.Exists(filePath))
            {
                logger.Log("Input file not found", LogSeverity.Error);
                return string.Empty;
            }

            return File.ReadAllText(filePath);
        }
    }
}