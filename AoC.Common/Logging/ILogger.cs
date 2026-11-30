namespace aoc_common.Logging;

public interface ILogger
{
    void Log(string message, LogSeverity logSeverity);
}
