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

            //This is not the best, takes 10 seconds for me to run, have to go over it again
            //But better than the first iteration, which took 48 seconds

            var result = 0;

            var pointsDupe = new HashSet<Point>();
            foreach (var point in points)
                pointsDupe.Add(point);

            int maxX = pointsDupe.Max(x => x.X);
            int maxY = pointsDupe.Max(x => x.Y);

            while (pointsDupe.Count() > 3)
            {
                var point = pointsDupe.ElementAt(0);

                foreach (var p2 in pointsDupe)
                {
                    if (point == p2)
                        continue;

                    Vector2 vectorToP2 = new Vector2(p2.X - point.X, p2.Y - point.Y);
                    Point p3 = new Point(Convert.ToInt32(p2.X - vectorToP2.Y), Convert.ToInt32(p2.Y + vectorToP2.X));
                    Point p4 = new Point(Convert.ToInt32(point.X - vectorToP2.Y), Convert.ToInt32(point.Y + vectorToP2.X));

                    var otherPointsInList = pointsDupe.Where(x => (x.X == p2.Y && x.Y == p3.Y) || (x.X == p4.X && x.Y == p4.Y));
                    if (otherPointsInList.Count() == 2)
                        result++;
                }

                pointsDupe.Remove(point);
            }
            return result.ToString();
        }
    }
}

