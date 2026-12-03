using AdventOfCode.Utils;
using System.Drawing;

namespace AdventOfCode2026
{
    internal class Day3 : Day
    {
        HashSet<Point> points = new HashSet<Point>();

        public Day3() : base(3)
        {
            for (int i = 0; i < lines.Count(); i++)
            {
                var line = lines.ElementAt(i);
                for (int j = 0; j < line.Length; j++)
                {
                    if (line[j] == '#')
                        points.Add(new Point(j, i));
                }
            }
        }

        public override string ProblemOne()
        {
            var result = 0;
            HashSet<Rectangle> rectangles = new HashSet<Rectangle>();

            while (points.Count() > 3)
            {
                var point = points.ElementAt(0);
                //all points qualifiying for the opposite corner with no same X or Y coordinate and same dif for length and height of the needed square
                var viableOppositePoints = points.Where(x => point.X != x.X && point.Y != x.Y && Math.Abs(point.Y - x.Y) == Math.Abs(point.X - x.X));
                foreach (var viableOppositePoint in viableOppositePoints)
                {
                    var otherCornerPoints = points.Where(x => (viableOppositePoint.X == x.X && point.Y == x.Y)
                                                                || (viableOppositePoint.Y == x.Y && point.X == x.X));
                    if (otherCornerPoints.Count() == 2)
                    {
                        result++;
                    }
                }
                points.Remove(point);
            }
            return result.ToString();
        }
    }
}

