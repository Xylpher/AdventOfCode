using AdventOfCode.Utils;

namespace AdventOfCode2026
{
    internal class Day2 : Day
    {
        private const string waypoints = "roygbv";
        private string program = "";

        public Day2() : base(2)
        {
            program = lines.First();
        }

        public override string ProblemOne()
        {
            var result = 0;

            int currentPos = 0;
            foreach (char c in program)
            {
                int nextPos = waypoints.IndexOf(c);
                result += GetDistance(currentPos, nextPos);
                currentPos = nextPos;
            }


            return result.ToString();
        }

        public override string ProblemTwo()
        {
            var result = 0;
            Dictionary<char, int> instructionCount = new Dictionary<char, int>();

            foreach (var item in program)
            {
                instructionCount.AddOrAppend(item, 1);
            }

            //r
            var currentPos = 0;
            if (instructionCount.ContainsKey(waypoints.First()))
                result += instructionCount[waypoints.First()] * waypoints.Length;

            //everything else
            for (int i = waypoints.Length - 1; i > 0; i--)
            {
                var c = waypoints[i];
                if (instructionCount.ContainsKey(c))
                {
                    var nextPos = waypoints.IndexOf(c);
                    result += GetDistance(currentPos, nextPos);
                    result += (instructionCount[c] - 1) * waypoints.Length;
                    currentPos = nextPos;
                }
            }


            return result.ToString();
        }


        private int GetDistance(int currentPos, int nextPos)
        {
            var distance = 0;
            if (nextPos == currentPos)
            {
                distance = waypoints.Length;
            }
            else if (nextPos > currentPos)
            {
                distance = nextPos - currentPos;
            }
            else
            {
                distance = waypoints.Length - currentPos + nextPos;
            }
            return distance;
        }
    }
}

