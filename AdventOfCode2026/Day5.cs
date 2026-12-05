using AdventOfCode.Utils;

namespace AdventOfCode2026
{
    internal class Day5 : Day
    {
        IEnumerable<string> buttons;
        HashSet<int> p1Results = new HashSet<int>();
        HashSet<int> p2Results = new HashSet<int>();

        public Day5() : base(5)
        {
            buttons = lines.First().Split(" ").Select(x => x.Trim(']').Trim('['));

        }

        public override string ProblemOne()
        {
            foreach (var button in buttons)
            {
                IterateP1(button, 0, 1, 3);
            }
            return p1Results.Sum().ToString();
        }

        public override string ProblemTwo()
        {
            foreach (var button in buttons)
            {
                IterateP2(button, 0);
            }
            return p2Results.Sum().ToString();
        }


        private void IterateP1(string button, int currentValue, int iteration, int maxIteration)
        {
            currentValue = PressButton(button, currentValue);

            if (iteration == maxIteration)
                p1Results.Add(currentValue);
            else
            {
                foreach (var nextButton in buttons)
                {
                    IterateP1(nextButton, currentValue, iteration + 1, maxIteration);
                }
            }
        }

        private void IterateP2(string button, int currentValue)
        {
            var nextValue = PressButton(button, currentValue);
            if (nextValue > 9999 || p2Results.Contains(nextValue))
                return;

            p2Results.Add(nextValue);
            foreach (var nextButton in buttons)
            {
                IterateP2(nextButton, nextValue);
            }
        }


        private int PressButton(string button, int currentValue)
        {
            var result = currentValue;
            if (button.Contains("*"))
            {
                var otherNumber = int.Parse(button.Substring(1));
                result *= otherNumber;
            }
            else if (button.Contains("/"))
            {
                var otherNumber = int.Parse(button.Substring(1));
                result = Convert.ToInt32(result / otherNumber);
            }
            else if (button.Contains("->"))
            {
                result = int.Parse(result.ToString().Replace(button.Substring(0, 1), button.Substring(3)));
            }
            else if (button.Contains("oct"))
            {
                result = Convert.ToInt32(Convert.ToString(result, 8));
            }
            else if (button.Contains("bksp"))
            {
                if (result < 10)
                    result = 0;
                else
                    result = result / 10;
            }
            else
            {
                result = result * 10 + Convert.ToInt32(button);
            }

            return result;

        }
    }
}

