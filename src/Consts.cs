namespace aoc_2025;

public static class Consts
{
    public const int year = 2025;
    public const string baseUri = "https://adventofcode.com";
    public const string userAgent = "gm-aoc-2025/1.0 (https://github.com/GessioMori/aoc-2025; gessiomori@protonmail.com)";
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
