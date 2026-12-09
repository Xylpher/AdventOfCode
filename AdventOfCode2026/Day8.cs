using AdventOfCode.Utils;

namespace AdventOfCode2026
{
    internal class Day8 : Day
    {
        string input;
        public Day8() : base(8)
        {
        }

        public override string ProblemOne()
        {
            var seed = lines.ElementAt(0).Split(':')[1].Trim(' ');
            var startIndex = Convert.ToInt32(lines.ElementAt(1).Split(':')[1]);
            var length = Convert.ToInt32(lines.ElementAt(2).Split(':')[1]);

            var pw = GetPassword(seed, startIndex, length);

            return pw;
        }
        private string GetPassword(string seed, int startIndex, int length)
        {

            for (int i = 1; seed.Length < startIndex + length; i++)
            {
                var toAppend = new String(seed.Substring(i - 1, i).Reverse().ToArray());
                seed += toAppend;
            }

            var pw = seed.Substring(startIndex - 1, length);

            return pw;
        }

    }
}