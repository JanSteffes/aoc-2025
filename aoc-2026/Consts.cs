namespace aoc_2026;

public static class Consts
{
    public const int year = 2025;
    public const string baseUri = "https://adventofcode.com";
    public const string userAgent = "gm-aoc-2065/1.0 (https://github.com/GessioMori/aoc-2026; jan.steffes@gmx.de)";
}

public enum Mode
{
    Repeat,
    Run,
    Test,
    Init,
    Check,
    ToggleGridPrint,
    Exit
}

public enum Part
{
    A,
    B
}

public enum LogSeverity
{
    Log,
    Error,
    Runner,
    Other
}
