using aoc_common.Interfaces;
using System.Diagnostics;

namespace aoc_2026.Solutions
{
    public class Solution05 : ISolution
    {
        public string RunPartA(string inputData)
        {
            var fancyMicrowave = new FancyMicrowave(inputData);
            const int maxButtonPresses = 3;
            var resultNumbers = new Dictionary<long, int[]> {
                { 0, [] } // init with zero button presses
            };
            var currentNumberOfButtonPresses = 1;
            while (currentNumberOfButtonPresses <= maxButtonPresses)
            {
                for (var buttonNumber = 0; buttonNumber < fancyMicrowave.GetNumberOfButtons(); buttonNumber++)
                {
                    var permutations = fancyMicrowave.GetPermutationsForButtonAndPresses(buttonNumber, currentNumberOfButtonPresses);
                    foreach (var permutation in permutations)
                    {
                        fancyMicrowave.Reset();
                        foreach (var nextButton in permutation)
                        {
                            var buttonToPress = fancyMicrowave.GetButton(nextButton);
                            fancyMicrowave.PressButton(buttonToPress);
                        }
                        var result = fancyMicrowave.GetDisplayValue();
                        resultNumbers.TryAdd(long.Parse(result), permutation);
                    }
                }
                currentNumberOfButtonPresses++;
            }
            OutputDebugInfo(fancyMicrowave, resultNumbers);
            return resultNumbers
                .Sum(r => r.Key)
                .ToString();
        }


        public string RunPartB(string inputData)
        {
            var fancyMicrowave = new FancyMicrowave(inputData);
            var resultNumbers = new Dictionary<long, int[]> {
                { 0, [] } // init with zero button presses
            };
            // run endless buttonPresses
            // if for one buttonPress number nothing changes, break
            // no need to repeat every permutation. Continue only with permutations that add numbers
            var currentNumberOfButtonPresses = 1;
            // first round
            var added = false;
            for (var buttonNumber = 0; buttonNumber < fancyMicrowave.GetNumberOfButtons(); buttonNumber++)
            {
                var permutations = fancyMicrowave.GetPermutationsForButtonAndPresses(buttonNumber, currentNumberOfButtonPresses);
                foreach (var permutation in permutations)
                {
                    fancyMicrowave.Reset();
                    foreach (var nextButton in permutation)
                    {
                        var buttonToPress = fancyMicrowave.GetButton(nextButton);
                        fancyMicrowave.PressButton(buttonToPress);
                    }
                    var result = fancyMicrowave.GetDisplayValue();
                    added |= resultNumbers.TryAdd(long.Parse(result), permutation);
                }
            }
            // now only continue to permutate the longest permutations that give new numbers
            // also: don't "reset" microwave, instead set display to number
            var lastAddedPermutations = resultNumbers.ToList();
            while (lastAddedPermutations.Any())
            {
                currentNumberOfButtonPresses++;
                var newLastAddedPermutations = new List<KeyValuePair<long, int[]>>();
                foreach (var permutation in lastAddedPermutations)
                {
                    for (var buttonNumber = 0; buttonNumber < fancyMicrowave.GetNumberOfButtons(); buttonNumber++)
                    {
                        var originalValue = permutation.Key.ToString();
                        fancyMicrowave.SetDisplay(originalValue);
                        var buttonToPress = fancyMicrowave.GetButton(buttonNumber);
                        fancyMicrowave.PressButton(buttonToPress);
                        if (fancyMicrowave.GetDisplayValue() == originalValue)
                        {
                            continue;
                        }
                        int[] newPermutation = [.. permutation.Value, buttonNumber];
                        var resultValue = long.Parse(fancyMicrowave.GetDisplayValue());
                        if (resultNumbers.TryAdd(resultValue, newPermutation))
                        {
                            newLastAddedPermutations.Add(new KeyValuePair<long, int[]>(resultValue, newPermutation));
                        }
                    }
                }
                lastAddedPermutations = newLastAddedPermutations;
            }
            return resultNumbers
                .Sum(r => r.Key)
                .ToString();
        }
        private static void OutputDebugInfo(FancyMicrowave fancyMicrowave, Dictionary<long, int[]> resultNumbers)
        {
#if DEBUG
            Debug.WriteLine($"Got {resultNumbers.Count} possible values:");
            foreach (var entry in resultNumbers.OrderBy(r => r.Key))
            {
                Debug.WriteLine($"{entry.Key}: " + string.Join(" ", entry.Value.Select(fancyMicrowave.GetButton)));
            }
            Debug.WriteLine("-----------------------------");
#endif
        }
    }

    class FancyMicrowave
    {
        private List<IFancyMicrowaveButton> Buttons { get; }

        private string _currentDisplayValue;

        public FancyMicrowave(string buttonsString)
        {
            var buttonDescriptions = buttonsString.Split(" ");
            Buttons = buttonDescriptions
                .Distinct()
                .Select(FancyMicrowaveButtonFactory.CreateButton)
                .ToList();
            _currentDisplayValue = "0";
        }
        public void SetDisplay(string valueToSet)
        {
            _currentDisplayValue = valueToSet;
        }

        public int GetNumberOfButtons()
        {
            return Buttons.Count;
        }

        public void PressButton(IFancyMicrowaveButton button)
        {
            _currentDisplayValue = button.Press(_currentDisplayValue);
        }

        public IFancyMicrowaveButton GetButton(int buttonNumber)
        {
            return Buttons[buttonNumber];
        }

        public string GetDisplayValue()
        {
            return _currentDisplayValue;
        }

        internal List<int[]> GetPermutationsForButtonAndPresses(int buttonNumber, int presses)
        {
            var permutations = new List<int[]>();
            permutations.AddRange(GetPermutationsRecursive([buttonNumber], presses));
            return permutations;
        }

        public List<int[]> GetPermutationsRecursive(int[] buttonPresses, int presses)
        {
            if (buttonPresses.Length == presses)
            {
                return [buttonPresses];
            }
            var listOfPermutations = new List<int[]>();
            for (int nextButtonNumber = 0; nextButtonNumber < Buttons.Count; nextButtonNumber++)
            {
                var permutation = GetPermutationsRecursive([.. buttonPresses, nextButtonNumber], presses);
                listOfPermutations.AddRange(permutation);
            }
            return listOfPermutations;
        }

        internal void Reset()
        {
            _currentDisplayValue = "0";
        }

        public override string ToString()
        {
            return _currentDisplayValue;
        }
    }

    interface IFancyMicrowaveButton
    {
        public string Press(string input);
    }

    static class FancyMicrowaveButtonFactory
    {
        public static IFancyMicrowaveButton CreateButton(string buttonString)
        {
            var rawValue = buttonString
                .Replace("[", string.Empty)
                .Replace("]", string.Empty);
            switch (rawValue)
            {
                case string number when int.TryParse(number, out var parsedNumber):
                    return new NumberButton(parsedNumber);
                case string multiply when multiply.StartsWith("*"):
                    return new MultiplyButton(multiply);
                case string divide when divide.StartsWith("/"):
                    return new DivideButton(divide);
                case string replace when replace.Contains("->"):
                    return new ReplaceButton(replace);
                case "oct":
                    return new OctButton();
                case "bksp":
                    return new BackspaceButton();
                default:
                    throw new ArgumentOutOfRangeException(nameof(rawValue));
            }
        }
    }

    internal class BackspaceButton : IFancyMicrowaveButton
    {
        public string Press(string input)
        {
            return long.Parse(input) == 0 || input.Length == 1 ?
                "0" :
                input.Substring(0, input.Length - 1);
        }

        public override string ToString()
        {
            return "Backspace";
        }
    }

    internal class OctButton : IFancyMicrowaveButton
    {
        public string Press(string input)
        {
            var longValue = long.Parse(input);
            var newValue = Convert.ToString(longValue, 8);
            if (newValue.Length > 4)
            {
                return input;
            }
            return newValue;
        }

        public override string ToString()
        {
            return "Octal";
        }
    }

    internal class ReplaceButton : IFancyMicrowaveButton
    {
        private readonly string _toReplace;
        private readonly string _replacement;

        public ReplaceButton(string replace)
        {
            var parts = replace.Split("->");
            _toReplace = parts[0];
            _replacement = parts[1];
        }

        public string Press(string input)
        {
            return input.Replace(_toReplace, _replacement);
        }

        public override string ToString()
        {
            return _toReplace + "->" + _replacement;
        }
    }

    internal class NumberButton : IFancyMicrowaveButton
    {
        private readonly int _number;

        public NumberButton(int number)
        {
            _number = number;
        }

        public string Press(string input)
        {
            if (input.Length == 4)
            {
                return input;
            }
            var numberInput = long.Parse(input);
            if (numberInput == 0)
            {
                return _number.ToString();
            }
            return input + _number;
        }

        public override string ToString()
        {
            return _number.ToString();
        }
    }

    class MultiplyButton : IFancyMicrowaveButton
    {
        private readonly int _multiplyValue;

        public MultiplyButton(string descriptionString)
        {
            _multiplyValue = int.Parse(descriptionString[1..]);
        }

        public string Press(string input)
        {
            var numberValue = long.Parse(input);
            var newValue = numberValue * _multiplyValue;
            var newValueString = newValue.ToString();
            if (newValueString.Length > 4)
            {
                return input;
            }
            return newValueString;
        }

        public override string ToString()
        {
            return "*" + _multiplyValue;
        }
    }

    internal class DivideButton : IFancyMicrowaveButton
    {
        private readonly int _divideValue;

        public DivideButton(string descriptionString)
        {
            _divideValue = int.Parse(descriptionString[1..]);
        }

        public string Press(string input)
        {
            var numberValue = long.Parse(input);
            var result = numberValue / _divideValue;
            return result.ToString();

        }
        public override string ToString()
        {
            return "/" + _divideValue;
        }
    }
}