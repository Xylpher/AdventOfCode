using AdventOfCode.Utils;
using System.Drawing;

namespace AdventOfCode2026
{
    internal class Day6 : Day
    {
        HashSet<Node> allNodes = new HashSet<Node>();
        Dictionary<int, IEnumerable<int>> lineValues = new Dictionary<int, IEnumerable<int>>();
        int estimatedDistance = int.MaxValue;

        public Day6() : base(6)
        {
            foreach (var line in lines)
            {
                var split = line.Split('-');
                var right = split[1].Split(',').Select(x => Convert.ToInt32(x));
                lineValues.Add(Convert.ToInt32(Convert.ToInt32(split[0])), right);
            }

            var firstNode = lineValues.First();
            var node = CreateNode(firstNode.Key, firstNode.Value);
            allNodes.Add(node);

            var missedNodes = lineValues.Keys.Where(id => !allNodes.Any(n => n.Id == id));
            foreach (var id in missedNodes)
            {
                allNodes.Add(CreateNode(id, lineValues[id]));
            }
        }

        public override string ProblemOne()
        {

            var cornerNodes = allNodes.Where(x => x.ConnectedNodes.Count() == 2);
            var edgeNodes = allNodes.Where(x => x.ConnectedNodes.Count() == 3);
            var innerNodes = allNodes.Where(x => x.ConnectedNodes.Count() == 4);

            estimatedDistance = Convert.ToInt32((edgeNodes.Count() + cornerNodes.Count()) / 3);
            List<Dictionary<Node, int>> distancesForCorderNodes = new List<Dictionary<Node, int>>();

            foreach (var node in cornerNodes)
            {
                var distances = new Dictionary<Node, int>();

                CalcDistances(node, null, 0, distances);
                distancesForCorderNodes.Add(distances);
            }

            foreach (var node in innerNodes)
            {
                if (!distancesForCorderNodes.All(x => x.ContainsKey(node)))
                    continue;

                var allDistances = distancesForCorderNodes.Select(x => x[node]);
                if (allDistances.Distinct().Count() == 1)
                {
                    return node.Id.ToString();
                }

            }

            return "";
        }

        public override string ProblemTwo()
        {
            var node1 = allNodes.First(x => x.Id == 1);
            var node2 = allNodes.First(x => x.Id == 2);
            var node3 = allNodes.First(x => x.Id == 3);

            var targetNode = allNodes.First(x => x.Id == 2026);
            estimatedDistance = allNodes.Count(x => x.ConnectedNodes.Count() == 2 || x.ConnectedNodes.Count() == 3);

            Dictionary<Node, int> node1Distances = new Dictionary<Node, int>();
            Dictionary<Node, int> node2Distances = new Dictionary<Node, int>();
            Dictionary<Node, int> node3Distances = new Dictionary<Node, int>();



            CalcDistances(node1, targetNode, 0, node1Distances);
            CalcDistances(node2, targetNode, 0, node2Distances);
            CalcDistances(node3, targetNode, 0, node3Distances);

            var distance1 = node1Distances[targetNode];
            var distance2 = node2Distances[targetNode];
            var distance3 = node3Distances[targetNode];

            var viablePoints1 = new HashSet<Point>();
            var p1 = new Point(47, 30);
            var p2 = new Point(29, 59);
            var p3 = new Point(56, 35);

            var viable2026fromP1 = GetAllPointsInDistance(p1, distance1);
            var viable2026fromP2 = GetAllPointsInDistance(p2, distance2);
            var viable2026fromP3 = GetAllPointsInDistance(p3, distance3);
            var viable2026Points = viable2026fromP1.Intersect(viable2026fromP2).Intersect(viable2026fromP3);


            var viableNextKeys = node1Distances.Keys.Intersect(node2Distances.Keys).Intersect(node3Distances.Keys).Except(new List<Node>() { node1, node2, node3 }).ToList();
            int keyIndex = 0;

            while (viable2026Points.Count() > 1)
            {

                //Triangulate new nodes we can define at 1 point, calc distances there to our target node and reduce viable points
                var nextNode = viableNextKeys.ElementAt(keyIndex);
                keyIndex++;

                var d1 = node1Distances[nextNode];
                var d2 = node2Distances[nextNode];
                var d3 = node3Distances[nextNode];


                var viableP1Points = GetAllPointsInDistance(p1, d1);
                var viableP2Points = GetAllPointsInDistance(p2, d2);
                var viableP3Points = GetAllPointsInDistance(p3, d3);

                var viableNextNodePoints = viableP1Points.Intersect(viableP2Points).Intersect(viableP3Points);
                if (viableNextNodePoints.Count() > 1)
                    continue;

                var newDistances = new Dictionary<Node, int>();
                CalcDistances(nextNode, targetNode, 0, newDistances);
                var newPoint = viableNextNodePoints.First();
                var viablePointsFromNextNode = GetAllPointsInDistance(newPoint, newDistances[targetNode]);

                viable2026Points = viable2026Points.Intersect(viablePointsFromNextNode);
            }

            var finalPoint = viable2026Points.First();
            return $"{finalPoint.X},{finalPoint.Y}";

        }

        private HashSet<Point> GetAllPointsInDistance(Point p, int distance)
        {
            HashSet<Point> points = new HashSet<Point>();
            //bottomleft counterclockwise
            for (int i = 0; i < distance; i++)
            {
                points.Add(new Point(p.X + distance - i, p.Y + i));
            }
            //topright counterclockwise
            for (int i = 0; i < distance; i++)
            {
                points.Add(new Point(p.X + i, p.Y - distance + i));
            }
            //bottomleft counterclockwise
            for (int i = 0; i < distance; i++)
            {
                points.Add(new Point(p.X - i, p.Y + distance - i));
            }
            //topleft counterclockwise
            for (int i = 0; i < distance; i++)
            {
                points.Add(new Point(p.X - distance + i, p.Y - i));
            }
            points.Add(new Point(p.X - distance, p.Y));
            points.Add(new Point(p.X + distance, p.Y));
            points.Add(new Point(p.X, p.Y + distance));
            points.Add(new Point(p.X, p.Y - distance));
            return points;
        }


        private void CalcDistances(Node currentNode, Node targetNode, int distanceTraveled, Dictionary<Node, int> calcedDistances)
        {
            if (distanceTraveled > estimatedDistance)
                return;

            if (calcedDistances.ContainsKey(currentNode) && distanceTraveled >= calcedDistances[currentNode])
                return;

            if (calcedDistances.ContainsKey(currentNode))
            {
                calcedDistances[currentNode] = distanceTraveled;
            }
            else
                calcedDistances.Add(currentNode, distanceTraveled);

            if (currentNode == targetNode)
                return;

            foreach (var nextNode in currentNode.ConnectedNodes)
            {
                CalcDistances(nextNode, targetNode, distanceTraveled + 1, calcedDistances);
            }
        }

        private Node CreateNode(int id, IEnumerable<int> connectedNodes)
        {
            var currentNode = new Node() { Id = id };
            allNodes.Add(currentNode);
            foreach (var connectedNode in connectedNodes)
            {
                var nextNode = allNodes.Where(x => x.Id == connectedNode).FirstOrDefault();
                if (nextNode == null)
                {
                    var param2 = lineValues.ContainsKey(connectedNode) ? lineValues[connectedNode] : new List<int>();
                    nextNode = CreateNode(connectedNode, param2);
                }

                currentNode.ConnectedNodes.Add(nextNode);
                nextNode.ConnectedNodes.Add(currentNode);
            }
            return currentNode;
        }

    }

    internal class Node
    {
        public int Id;
        public HashSet<Node> ConnectedNodes = new HashSet<Node>();
    }
}