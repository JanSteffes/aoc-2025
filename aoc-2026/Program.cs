using AocConnection;
using aoc_common.Classes;
using aoc_common.Interfaces;
using aoc_common.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace aoc_2026;

public class Program
{
    static void Main()
    {
        ServiceProvider serviceProvider = new ServiceCollection()
            .AddSingleton<ILogger, ConsoleLogger>()
            .AddSingleton<ISolutionManager>(provider => new SolutionManager(
                provider.GetRequiredService<ILogger>(),
                typeof(Program).Assembly))
            .AddSingleton<ISolutionChecker, SolutionChecker>()
            .AddSingleton<ILastExecutionManager, LastExecutionManager>()
            .AddSingleton<IAocClient>(_ => new AocHttpClient(
                baseUri: Consts.baseUri,
                year: Consts.year,
                sessionCookie: GetSessionCookie(),
                userAgent: Consts.userAgent))
            .AddSingleton<IRunner, ConsoleRunner>()
            .AddSingleton<ITestManager, TestManager>()
            .AddSingleton<IController>(provider => new ConsoleController(
                provider.GetRequiredService<IRunner>(),
                provider.GetRequiredService<IAocClient>(),
                provider.GetRequiredService<ILogger>(),
                provider.GetRequiredService<ISolutionManager>(),
                provider.GetRequiredService<ILastExecutionManager>(),
                provider.GetRequiredService<ITestManager>(),
                provider.GetRequiredService<ISolutionChecker>(),
                Consts.year))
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
