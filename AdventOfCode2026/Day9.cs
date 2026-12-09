using AdventOfCode.Utils;
using System.Drawing;

namespace AdventOfCode2026
{
    internal class Day9 : Day
    {
        Dictionary<Point, MainBoardNode> nodeDirectoy = new Dictionary<Point, MainBoardNode>();

        public Day9() : base(9)
        {
            for (int y = 0; y < lines.Count(); y++)
            {
                var line = lines.ElementAt(y);
                for (int x = 0; x < line.Length; x++)
                {
                    var c = line[x];
                    if (c == '#')
                        continue;

                    var node = new MainBoardNode();
                    node.Sign = c;
                    var location = new Point(x, y);
                    node.Location = location;
                    nodeDirectoy.Add(location, node);



                    var topLocation = new Point(x, y - 1);
                    var bottomLocation = new Point(x, y + 1);
                    var leftLocation = new Point(x - 1, y);
                    var rightLocation = new Point(x + 1, y);
                    if (nodeDirectoy.ContainsKey(topLocation))
                    {
                        var topNode = nodeDirectoy[topLocation];
                        topNode.Bottom = node;
                        node.Top = topNode;
                    }
                    if (nodeDirectoy.ContainsKey(bottomLocation))
                    {
                        var bottomNode = nodeDirectoy[bottomLocation];
                        bottomNode.Top = node;
                        node.Bottom = bottomNode;
                    }
                    if (nodeDirectoy.ContainsKey(rightLocation))
                    {
                        var rightNode = nodeDirectoy[rightLocation];
                        rightNode.Left = node;
                        node.Right = rightNode;
                    }
                    if (nodeDirectoy.ContainsKey(leftLocation))
                    {
                        var leftNode = nodeDirectoy[leftLocation];
                        leftNode.Right = node;
                        node.Left = leftNode;
                    }
                }
            }
        }

        public override string ProblemOne()
        {
            var changed = true;
            while (changed)
            {
                changed = false;

                var nodesChanged = 0;
                var indecisiveNodes = nodeDirectoy.Values.Where(x => x.Sign == '.').ToList();
                foreach (var node in indecisiveNodes)
                {
                    if (node.FindSign())
                        nodesChanged++;
                }
                if (nodesChanged > 0)
                    changed = true;
            }

            long score = 0;
            foreach (var node in nodeDirectoy.Values)
                score += node.GetPrintScore();
            return score.ToString();
        }
    }



    internal class MainBoardNode
    {
        static Dictionary<char, int> printCosts = new Dictionary<char, int>()
        {
            {'.', 0 },
            {'|',2 },
            {'-', 3 },
            {'F', 5 },
            {'7',7 },
            {'L', 11 },
            {'J', 13 }
        };

        internal Point Location;
        internal char Sign = '.';
        internal MainBoardNode Top;
        internal MainBoardNode Right;
        internal MainBoardNode Bottom;
        internal MainBoardNode Left;

        internal int GetPrintScore()
        {
            return printCosts[Sign] * (1 + Location.Y + (Location.X * 1000));
        }

        internal bool FindSign()
        {
            if (Sign != '.')
                return false;

            var topConnection = TestSide(Top, Side.Top);
            var bottomConnection = TestSide(Bottom, Side.Bottom);
            var leftConnection = TestSide(Left, Side.Left);
            var rightConnection = TestSide(Right, Side.Right);

            List<TestResult> results = new List<TestResult>() { topConnection, rightConnection, bottomConnection, leftConnection };

            if (results.Count(x => x == TestResult.Blocked) == 2)
            {
                if (topConnection == TestResult.Blocked && bottomConnection == TestResult.Blocked)
                    Sign = '-';
                else if (topConnection == TestResult.Blocked && rightConnection == TestResult.Blocked)
                    Sign = '7';
                else if (topConnection == TestResult.Blocked && leftConnection == TestResult.Blocked)
                    Sign = 'F';
                else if (bottomConnection == TestResult.Blocked && rightConnection == TestResult.Blocked)
                    Sign = 'J';
                else if (bottomConnection == TestResult.Blocked && leftConnection == TestResult.Blocked)
                    Sign = 'L';
                else if (leftConnection == TestResult.Blocked && rightConnection == TestResult.Blocked)
                    Sign = '|';

                return true;
            }
            else if (results.Count(x => x == TestResult.Connected) == 2)
            {

                if (topConnection == TestResult.Connected && bottomConnection == TestResult.Connected)
                    Sign = '|';
                else if (topConnection == TestResult.Connected && rightConnection == TestResult.Connected)
                    Sign = 'L';
                else if (topConnection == TestResult.Connected && leftConnection == TestResult.Connected)
                    Sign = 'J';
                else if (bottomConnection == TestResult.Connected && rightConnection == TestResult.Connected)
                    Sign = 'F';
                else if (bottomConnection == TestResult.Connected && leftConnection == TestResult.Connected)
                    Sign = '7';
                else if (leftConnection == TestResult.Connected && rightConnection == TestResult.Connected)
                    Sign = '-';
                return true;
            }

            return false;
        }

        private TestResult TestSide(MainBoardNode node, Side side)
        {
            if (node == null)
                return TestResult.Blocked;
            if (node.Sign == '.')
                return TestResult.Open;

            if (side == Side.Top)
            {
                switch (node.Sign)
                {
                    case 'F':
                    case '7':
                    case '|':
                        return TestResult.Connected;
                    case 'J':
                    case 'L':
                    case '-':
                        return TestResult.Blocked;
                }
            }
            else if (side == Side.Right)
            {
                switch (node.Sign)
                {
                    case '7':
                    case 'J':
                    case '-':
                        return TestResult.Connected;
                    case 'F':
                    case '|':
                    case 'L':
                        return TestResult.Blocked;
                }
            }
            else if (side == Side.Bottom)
            {
                switch (node.Sign)
                {
                    case '|':
                    case 'J':
                    case 'L':
                        return TestResult.Connected;
                    case 'F':
                    case '7':
                    case '-':
                        return TestResult.Blocked;
                }
            }
            else if (side == Side.Left)
            {
                switch (node.Sign)
                {
                    case 'F':
                    case 'L':
                    case '-':
                        return TestResult.Connected;
                    case '|':
                    case '7':
                    case 'J':
                        return TestResult.Blocked;
                }
            }

            return TestResult.Indecisive;
        }

        enum Side
        {
            Top,
            Right,
            Bottom,
            Left
        }

        enum TestResult
        {
            Open,
            Blocked,
            Connected,
            Indecisive
        }

    }
}