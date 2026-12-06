using AdventOfCode.Utils;

namespace AdventOfCode2026
{
    internal class Day6 : Day
    {
        HashSet<Node> allNodes = new HashSet<Node>();
        Dictionary<int, IEnumerable<int>> lineValues = new Dictionary<int, IEnumerable<int>>();
        Dictionary<Node, int> distanceCalc = new Dictionary<Node, int>();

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

                CalcDistances(node, 0, distances);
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

        private void CalcDistances(Node currentNode, int distanceTraveled, Dictionary<Node, int> calcedDistances)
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

            foreach (var nextNode in currentNode.ConnectedNodes)
            {
                CalcDistances(nextNode, distanceTraveled + 1, calcedDistances);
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