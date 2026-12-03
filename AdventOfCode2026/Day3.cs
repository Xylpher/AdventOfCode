using AdventOfCode.Utils;
using System.Drawing;
using System.Numerics;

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
            var pointsDupe = new HashSet<Point>();
            foreach (var point in points)
                pointsDupe.Add(point);

            while (pointsDupe.Count() > 3)
            {
                var point = pointsDupe.ElementAt(0);
                //all points qualifiying for the opposite corner with no same X or Y coordinate and same dif for length and height of the needed square
                var viableOppositePoints = pointsDupe.Where(x => point.X != x.X && point.Y != x.Y && Math.Abs(point.Y - x.Y) == Math.Abs(point.X - x.X));
                foreach (var viableOppositePoint in viableOppositePoints)
                {
                    var otherCornerPoints = pointsDupe.Where(x => (viableOppositePoint.X == x.X && point.Y == x.Y)
                                                                || (viableOppositePoint.Y == x.Y && point.X == x.X));
                    if (otherCornerPoints.Count() == 2)
                    {
                        result++;
                    }
                }
                pointsDupe.Remove(point);
            }
            return result.ToString();
        }

        public override string ProblemTwo()
        {

            //This is no good solution, takes 48 seconds for me to run, have to go over it again

            var result = 0;

            var pointsDupe = new HashSet<Point>();
            foreach (var point in points)
                pointsDupe.Add(point);

            int maxX = pointsDupe.Max(x => x.X);
            int maxY = pointsDupe.Max(x => x.Y);

            while (pointsDupe.Count() > 3)
            {
                var point = pointsDupe.ElementAt(0);
                //all points qualifiying for the opposite corner with no same X or Y coordinate
                //Same dif in x an y is now obsolete bc of rotation
                var viableOppositePoints = pointsDupe.Where(x => (point.X > 0 || x.X > 0) && (point.Y > 0 || x.Y > 0)
                                                                && (point.X < maxX || x.X < maxX) && (point.Y < maxY || x.Y < maxY)).ToList();
                foreach (var viableOppositePoint in viableOppositePoints)
                {
                    var otherPoints = pointsDupe.Where(x => x != point && x != viableOppositePoint);
                    foreach (var p in otherPoints)
                    {
                        Vector2 vector = new Vector2(p.X - point.X, p.Y - point.Y);
                        var calculatedOppositeX = p.X - vector.Y;
                        var calculatedOppositeY = p.Y + vector.X;

                        if (!(calculatedOppositeX == viableOppositePoint.X && calculatedOppositeY == viableOppositePoint.Y))
                            continue;

                        if (otherPoints.Any(x => x.X == point.X - vector.Y && x.Y == point.Y + vector.X))
                            result++;

                    }
                }

                pointsDupe.Remove(point);
            }

            return result.ToString();
        }
    }
}

