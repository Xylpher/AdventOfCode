using AdventOfCode.Utils;

namespace AdventOfCode2025
{
    internal class Day10 : Day
    {
        Dictionary<bool[], int> buttonPressesForLightStates;
        Dictionary<int[], int> buttonPressesForJoltageStates;

        bool[] ExpectedResultLights;
        int[] ExpectedResultJoltage;

        int maxJoltageIterationFound = int.MaxValue;

        public Day10() : base(10)
        {
        }

        public override string ProblemOne()
        {
            long result = 0;
            foreach (var line in lines)
            {
                bool[] currentlyActiveLights;
                List<int[]> buttons = new List<int[]>();

                var splits = line.Split(' ');

                ExpectedResultLights = splits[0].Substring(1, splits[0].Length - 2).Select(x => x == '#').ToArray();
                currentlyActiveLights = new bool[ExpectedResultLights.Length];

                buttonPressesForLightStates = new Dictionary<bool[], int>();
                buttonPressesForLightStates.Add(currentlyActiveLights.ToArray(), 0);
                for (int i = 1; i < splits.Length - 1; i++)
                {
                    var buttonControl = splits[i].Substring(1, splits[i].Length - 2).Split(',').Select(x => Int32.Parse(x)).ToArray();
                    buttons.Add(buttonControl);
                }

                foreach (var button in buttons)
                {
                    var possibleButtons = buttons.ToList();
                    possibleButtons.Remove(button);
                    PressButtonLights(button, currentlyActiveLights.ToArray(), possibleButtons, 1);
                }

                result += buttonPressesForLightStates[ExpectedResultLights];
            }

            return result.ToString();
        }

        private void PressButtonLights(int[] button, bool[] currentState, IEnumerable<int[]> possibleButtonsNext, int iteration)
        {
            var newState = currentState.ToArray();
            foreach (var index in button)
                newState[index] = !currentState[index];

            bool isExpectedResult = Enumerable.SequenceEqual(newState, ExpectedResultLights);

            if (isExpectedResult)
            {
                if (buttonPressesForLightStates.ContainsKey(ExpectedResultLights))
                {
                    if (buttonPressesForLightStates[ExpectedResultLights] > iteration)
                        buttonPressesForLightStates[ExpectedResultLights] = iteration;
                }
                else
                {
                    buttonPressesForLightStates.Add(ExpectedResultLights, iteration);
                }
                return;
            }
            else
            {
                if (buttonPressesForLightStates.ContainsKey(ExpectedResultLights) && buttonPressesForLightStates[ExpectedResultLights] <= iteration)
                    return;

                var key = buttonPressesForLightStates.Keys.Where(x => Enumerable.SequenceEqual(newState, x)).FirstOrDefault();
                if (key != null)
                {
                    if (buttonPressesForLightStates[key] > iteration)
                        buttonPressesForLightStates[key] = iteration;
                    else
                        return;
                }
                else
                {
                    buttonPressesForLightStates.Add(newState, iteration);
                }
            }

            foreach (var nextButton in possibleButtonsNext)
            {
                var possibleButtons = possibleButtonsNext.ToList();
                possibleButtons.Remove(nextButton);
                PressButtonLights(nextButton, newState, possibleButtons, iteration + 1);
            }
        }

        public override string ProblemTwo()
        {
            long result = 0;
            foreach (var line in lines)
            {
                int[] currentlyActiveJoltage;
                List<int[]> buttons = new List<int[]>();
                maxJoltageIterationFound = int.MaxValue;
                var splits = line.Split(' ');

                ExpectedResultJoltage = splits[splits.Count() - 1].Substring(1, splits[splits.Count() - 1].Length - 2).Split(',').Select(x => Int32.Parse(x)).ToArray();
                currentlyActiveJoltage = new int[ExpectedResultJoltage.Length];

                buttonPressesForJoltageStates = new Dictionary<int[], int>();

                for (int i = 1; i < splits.Length - 1; i++)
                {
                    var buttonControl = splits[i].Substring(1, splits[i].Length - 2).Split(',').Select(x => Int32.Parse(x)).ToArray();
                    buttons.Add(buttonControl);
                }

                Dictionary<int, int> count = new Dictionary<int, int>();
                foreach (var array in buttons)
                {
                    foreach (var val in array)
                        count.AddOrAppend(val, 1);
                }
                var singleKeys = count.Keys.Where(x => count[x] == 1);

                int startIteration = 1;
                foreach (var key in singleKeys)
                {
                    var button = buttons.Where(x => x.Contains(key)).First();
                    ApplyButton(currentlyActiveJoltage, button, ExpectedResultJoltage[key]);
                    startIteration += ExpectedResultJoltage[key];
                    buttons.Remove(button);
                }

                foreach (var button in buttons)
                {
                    PressButtonJoltage(button, currentlyActiveJoltage, buttons, startIteration);
                }

                result += buttonPressesForJoltageStates[ExpectedResultJoltage];
            }

            return result.ToString();
        }

        private void PressButtonJoltage(int[] button, int[] currentState, List<int[]> possibleButtonsNext, int iteration)
        {
            var newState = currentState.ToArray();

            ApplyButton(newState, button);

            List<int[]> nextIterationButtons = possibleButtonsNext;
            bool isExpectedResult = true;
            bool saveResult = false;
            for (int i = 0; i < newState.Length; i++)
            {
                if (newState[i] == ExpectedResultJoltage[i])
                {
                    saveResult = true;
                    nextIterationButtons = nextIterationButtons.ToList();
                    nextIterationButtons.RemoveAll(x => x.Contains(i));
                }
                else
                    isExpectedResult = false;
            }

            if (isExpectedResult)
            {
                if (buttonPressesForJoltageStates.ContainsKey(ExpectedResultJoltage))
                {
                    if (buttonPressesForJoltageStates[ExpectedResultJoltage] > iteration)
                    {
                        buttonPressesForJoltageStates[ExpectedResultJoltage] = iteration;
                        maxJoltageIterationFound = iteration;
                    }
                }
                else
                {
                    buttonPressesForJoltageStates.Add(ExpectedResultJoltage, iteration);
                    maxJoltageIterationFound = iteration;
                }
                buttonPressesForJoltageStates.Where(x => x.Value > iteration).Select(x => buttonPressesForJoltageStates.Remove(x.Key));
                return;
            }
            else if (saveResult && nextIterationButtons.Count > 0)
            {
                if (buttonPressesForJoltageStates.ContainsKey(ExpectedResultJoltage) && buttonPressesForJoltageStates[ExpectedResultJoltage] <= iteration)
                    return;

                var key = buttonPressesForJoltageStates.Keys.Where(x => Enumerable.SequenceEqual(newState, x)).FirstOrDefault();

                if (key != null)
                {
                    if (buttonPressesForJoltageStates[key] > iteration)
                        buttonPressesForJoltageStates[key] = iteration;
                    else
                        return;
                }
                else
                {
                    buttonPressesForJoltageStates.Add(newState, iteration);
                }
            }

            if (maxJoltageIterationFound <= iteration + 1)
                return;

            for (int i = 0; i < ExpectedResultJoltage.Count(); i++)
            {
                if (ExpectedResultJoltage[i] - newState[i] > maxJoltageIterationFound - iteration)
                    return;
            }

            foreach (var nextButton in nextIterationButtons.OrderByDescending(x => x.Length))
            {
                PressButtonJoltage(nextButton, newState, nextIterationButtons, iteration + 1);
            }
        }

        private void ApplyButton(int[] joltages, int[] button, int amount = 1)
        {
            foreach (var index in button)
                joltages[index] += amount;
        }
    }
}


