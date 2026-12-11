using AoC.TestCommons.Utils;
using aoc_common.Interfaces;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace aoc_2026.Tests
{
    [TestFixture]
    internal class GenericSolutionTests
    {
        [TestCase("1", 1, "A")]
        [TestCase("1", 1, "B")]
        [TestCase("2", 1, "A")]
        [TestCase("2", 2, "B")]
        [TestCase("3", 1, "A")]
        [TestCase("3", 2, "B")]
        [TestCase("4", 1, "A")]
        [TestCase("4", 2, "B")]
        [TestCase("5", 1, "A")]
        [TestCase("5", 1, "B")]
        [TestCase("6", 1, "A")]
        [TestCase("6", 1, "B")]
        [TestCase("7", 1, "A")]
        [TestCase("7", 1, "B")]
        [TestCase("8", 1, "A")]
        [TestCase("8", 1, "B")]
        [TestCase("9", 1, "A")]
        [TestCase("9", 1, "B")]
        [TestCase("10", 1, "A")]
        [TestCase("10", 1, "B")]
        [TestCase("11", 1, "A")]
        [TestCase("11", 1, "B")]
        [TestCase("12", 1, "A")]
        [TestCase("12", 1, "B")]
        public void TestCaseTests(int day, int testNumber, string part)
        {
            OnlyRunIfDayReached(day);

            // arrange
            var solutionClass = GetSolutionClass(day);

            var testManager = new UnitTestManager(new MyLogger(), Path.Combine(AppContext.BaseDirectory, "Tests"));
            var testCasesForDay = testManager.Parse(day);
            var testCase = testCasesForDay.FirstOrDefault(test => test.TestNumber == testNumber);
            OnlyRunIfTestCaseExists(testCase);
            var expected = part == "A" ? testCase.AnswerA : testCase.AnswerB;
            var input = testCase.Input;

            // act
            var result = part == "A" ? solutionClass.RunPartA(input) : solutionClass.RunPartB(input);

            // assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [TestCase("1", 1, "A", "39288496", 1)]
        [TestCase("1", 1, "B", "102181716", 1)]
        [TestCase("2", 1, "A", "3600", 1)]
        [TestCase("2", 1, "B", "5911", 1)]
        [TestCase("3", 1, "A", "408", 1)]
        [TestCase("3", 1, "B", "2529", 1)]
        [TestCase("4", 1, "A", "8122", 1)]
        [TestCase("4", 2, "B", "1902", 1)]
        [TestCase("5", 1, "A", "18827", 1)]
        [TestCase("5", 1, "B", "40752998", 1)]
        [TestCase("6", 1, "A", "TODO", 1)]
        [TestCase("6", 1, "B", "TODO", 1)]
        [TestCase("7", 1, "A", "TODO", 1)]
        [TestCase("7", 1, "B", "TODO", 1)]
        [TestCase("8", 1, "A", "TODO", 1)]
        [TestCase("8", 1, "B", "TODO", 1)]
        [TestCase("9", 1, "A", "TODO", 1)]
        [TestCase("9", 1, "B", "TODO", 1)]
        [TestCase("10", 1, "A", "TODO", 1)]
        [TestCase("10", 1, "B", "TODO", 1)]
        [TestCase("11", 1, "A", "TODO", 1)]
        [TestCase("11", 1, "B", "TODO", 1)]
        [TestCase("12", 1, "A", "TODO", 1)]
        [TestCase("12", 1, "B", "TODO", 1)]
        public void InputCaseTests(int day, int testNumber, string part, string expectedResult, int maxSecondsToRun)
        {
            OnlyRunIfDayReached(day);
            OnlyRunIfValid(expectedResult);

            // arrange
            var solutionClass = GetSolutionClass(day);

            var testManager = new InputTestManager(new MyLogger(), Path.Combine(AppContext.BaseDirectory, "Inputs"));
            var testCase = testManager.Parse(day);
            var input = testCase.First().Input;

            // act
            var sw = Stopwatch.StartNew();
            var result = part == "A" ? solutionClass.RunPartA(input) : solutionClass.RunPartB(input);
            sw.Stop();

            // assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(expectedResult));
                Assert.That(sw.Elapsed.TotalSeconds, Is.LessThanOrEqualTo(maxSecondsToRun));
            });
        }

        private void OnlyRunIfValid(string expectedResult)
        {
            if (expectedResult == "TODO")
            {
                Assert.Ignore();
            }
        }

        private static void OnlyRunIfDayReached(int day)
        {
            if (DateTime.UtcNow < new DateTime(2026, 12, day))
            {
                Assert.Ignore();
            }
        }

        private void OnlyRunIfTestCaseExists([NotNull] TestCase? testCase)
        {
            if (testCase == null)
            {
                Assert.Ignore();
            }
        }

        private static ISolution GetSolutionClass(int day)
        {
            var aoc2026Assembly = typeof(Program).Assembly;
            var typeToSearchFor = "Solution" + (day > 9 ? day : "0" + day);
            var solutionType = aoc2026Assembly.GetTypes().First(t => t.Name.Contains(typeToSearchFor));
            var instanceOftype = (ISolution)(Activator.CreateInstance(solutionType) ?? throw new Exception($"Failed to create instancer of type {solutionType.Name}!"));
            return instanceOftype;
        }
    }
}
