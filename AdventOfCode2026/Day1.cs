using AdventOfCode.Utils;

namespace AdventOfCode2026
{
    internal class Day1 : Day
    {

        private IOrderedEnumerable<KeyValuePair<int, int>> orderedIdByCount = null;

        public Day1() : base(1)
        {
            Dictionary<int, int> idCount = new Dictionary<int, int>();

            foreach (var item in lines)
            {
                idCount.AddOrAppend(int.Parse(item), 1);
            }
            orderedIdByCount = idCount.OrderBy(x => x.Value);
        }

        public override string ProblemOne()
        {
            var result = 1;
            for (int i = orderedIdByCount.Count() - 1; i > orderedIdByCount.Count() - 4; i--)
            {
                result *= orderedIdByCount.ElementAt(i).Key;
            }
            return result.ToString();
        }

        public override string ProblemTwo()
        {

            var result = 1;
            for (int i = 0; i < 3; i++)
            {
                result *= orderedIdByCount.ElementAt(i).Key;
            }
            return result.ToString();
        }
    }
}

