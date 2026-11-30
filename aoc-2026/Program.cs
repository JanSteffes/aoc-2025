using AocConnection;
using aoc_common.Logging;
using aoc_2026.Classes;
using aoc_2026.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace aoc_2026;

public class Program
{
    static void Main()
    {
        ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<ILogger, ConsoleLogger>()
            .AddSingleton<ISolutionManager, SolutionManager>()
            .AddSingleton<ISolutionChecker, SolutionChecker>()
            .AddSingleton<ILastExecutionManager, LastExecutionManager>()
            .AddSingleton<IAocClient>(_ => new AocHttpClient(
                baseUri: Consts.baseUri,
                year: Consts.year,
                sessionCookie: GetSessionCookie(),
                userAgent: Consts.userAgent))
            .AddSingleton<IRunner, ConsoleRunner>()
            .AddSingleton<ITestManager, TestManager>()
            .AddSingleton<IController, ConsoleController>()
            .BuildServiceProvider();

        IController inputController = serviceProvider.GetRequiredService<IController>();
        inputController.Run();
    }

    private static string? GetSessionCookie()
    {
        string filePath = Path.Combine("ProgramUtils", "session-cookie.txt");
        return File.Exists(filePath) ? File.ReadAllText(filePath) : null;
    }
}
