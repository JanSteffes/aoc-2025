using System.Diagnostics;

namespace AoC.TestCommons.Utils
{
    public class MyLogger : IMyLogger
    {
        public void Log(string message, LogSeverity logSeverity)
        {
            Debug.WriteLine(message);
        }
    }
}
