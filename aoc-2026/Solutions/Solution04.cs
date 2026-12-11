using aoc_common.Interfaces;
using aoc_common.SolutionUtils;
using System.Diagnostics.CodeAnalysis;

namespace aoc_2026.Solutions;

public class Solution04 : ISolution
{
    private const char variableChar = '?';

    public string RunPartA(string inputData)
    {
        var barcodes = ParseUtils.ParseIntoLines(inputData);
        var instructions = 0L;
        foreach (var barcode in barcodes)
        {
            var count = calculateInstructionCount(barcode);
            instructions += count;
        }
        return instructions.ToString();
    }

    public string RunPartB(string inputData)
    {
        var cleanedBarcode = inputData.Replace("\n", string.Empty)
            .Replace("\r", string.Empty);
        var count = calculateInstructionCount(cleanedBarcode);
        return count.ToString();
    }

    private long calculateInstructionCount(string barcode)
    {
        var code = barcode.ToCharArray();
        if (TryFindEasyPattern(code, out var length))
        {
            return length.Value;
        }
        return FindMatchingPattern(code);
    }

    private long FindMatchingPattern(char[] code)
    {
        // start with first two chars
        var length = 2;
        var pattern = code[..length];
        while (pattern.Length < code.Length)
        {
            if (PatternMatches(code, pattern))
            {
                return length;
            }
            // not matching, extend pattern by next char
            length++;
            pattern = code[..length];
        }
        return code.Length;
    }

    private bool PatternMatches(char[] code, char[] pattern)
    {
        // index of char in (pattern + length of pattern) * iteration
        // build hashsets of char and '?' and if can add and length > 2 = error
        var patternColumnChars = pattern
            .Select(p =>
            {
                var hashSet = new HashSet<char> { p };
                _ = hashSet.Add(variableChar);
                return hashSet;
            })
            .ToList();
        // get how often we have to iterate, e.g. how often pattern repeats in code
        var iterations = code.Length / pattern.Length;
        var currentIteration = 1;
        while (currentIteration <= iterations)
        {
            for (var charInPatternIndex = 0; charInPatternIndex < pattern.Length; charInPatternIndex++)
            {
                var charInPattern = pattern[charInPatternIndex];
                var charInCodeIndex = charInPatternIndex + (pattern.Length * currentIteration);
                if (code.Length == charInCodeIndex)
                {
                    // code length reached, if so far without error we save
                    return true;
                }
                var charInCode = code[charInCodeIndex];
                var currentColumnChars = patternColumnChars[charInPatternIndex];
                if (currentColumnChars.Add(charInCode) && currentColumnChars.Count > 2)
                {
                    // more than one actual color = error, not matching pattern
                    return false;
                }
            }
            currentIteration++;
        }
        return true;
    }

    private bool TryFindEasyPattern(char[] chars, [NotNullWhen(true)] out long? length)
    {
        length = null;
        // like ????? or bbbb
        if (chars.Distinct().Count() == 1)
        {
            length = 1;
            return true;
        }
        // like ??g???
        if (chars.Distinct().Count() == 2 && chars.Any(c => c == variableChar))
        {
            length = 1;
            return true;
        }
        return false;
    }
}