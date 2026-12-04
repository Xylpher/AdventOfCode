using AdventOfCode.Utils;

namespace AdventOfCode2026
{
    internal class Day4 : Day
    {
        public Day4() : base(4)
        {
        }

        public override string ProblemOne()
        {
            var result = FindMinInstructionsCount(lines);
            return result.ToString();
        }

        public override string ProblemTwo()
        {
            var result = 0;
            var longCode = String.Join("", lines);

            result = FindMinInstructionsCount(new List<string> { longCode });

            return result.ToString();
        }


        private int FindMinInstructionsCount(IEnumerable<string> codes)
        {
            var result = 0;

            foreach (var code in codes)
            {
                var distincts = code.Distinct().ToList();
                distincts.Remove('?');
                if (distincts.Count < 2)
                {
                    result++;
                    continue;
                }

                for (int i = 1; i <= code.Length; i++)
                {
                    var subStrings = GetSubStringsOfLength(code, i);
                    if (subStrings.Count == 1)
                    {
                        result += i;
                        break;
                    }

                    bool broke = false;
                    for (int j = 0; j < i; j++)
                    {
                        var charsAtIndex = subStrings.Select(x => x.ElementAt(j)).ToHashSet();
                        charsAtIndex.Remove('?');
                        if (charsAtIndex.Count > 1)
                        {
                            broke = true;
                            break;
                        }
                    }

                    if (!broke)
                    {
                        result += i;
                        break;
                    }
                }
            }
            return result;
        }


        private HashSet<string> GetSubStringsOfLength(string wholeString, int substringLength)
        {
            var retVal = new HashSet<string>();
            var currentPos = 0;
            while (currentPos < wholeString.Length)
            {
                if (currentPos + substringLength > wholeString.Length)
                {
                    var dif = wholeString.Length - currentPos;
                    var substring = wholeString.Substring(currentPos, dif);
                    while (substring.Length < substringLength)
                        substring += "?";
                    retVal.Add(substring);
                }
                else
                {
                    var substring = wholeString.Substring(currentPos, substringLength);
                    retVal.Add(substring);
                }
                currentPos += substringLength;
            }
            return retVal;
        }
    }
}

