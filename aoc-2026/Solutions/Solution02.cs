using aoc_common.Interfaces;

namespace aoc_2026.Solutions;

public class Solution02 : ISolution
{
    private const string wayPoints = "roygbv";

    public string RunPartA(string inputData)
    {
        var route = inputData.Trim().ToCharArray();
        return CalculateRouteLength(route);
    }

    public string RunPartB(string inputData)
    {
        var wayPointCosts = GetWaypointCosts();
        var route = inputData.Trim().ToCharArray();
        var newRoute = GetNewRoute(route, wayPointCosts);
        var result = CalculateRouteLength(newRoute);
        return result;
    }


    private string CalculateRouteLength(char[] route)
    {
        var wayPointCosts = GetWaypointCosts();
        var lastIndex = route.Length;
        var cost = 0L;
        var currentWaypoint = wayPoints[0];
        for (var index = 0; index < lastIndex; index++)
        {
            var wayPointToReach = route[index];
            cost += wayPointCosts[currentWaypoint][wayPointToReach];
            currentWaypoint = wayPointToReach;
        }
        return cost.ToString();
    }

    private char[] GetNewRoute(char[] routeWayPoints,
        Dictionary<char, Dictionary<char, int>> wayPointCosts)
    {
        var countOfWaypointEntries = routeWayPoints
            .CountBy(rw => rw)
            .ToDictionary(rw => rw.Key, rw => rw.Value);
        RemoveNotContainedWaypoints(wayPointCosts, countOfWaypointEntries.Keys);
        var currentWayPoint = routeWayPoints[0];
        var newRoute = string.Empty;
        do
        {
            // get next highest cost
            var highestCostWaypoint = wayPointCosts[currentWayPoint]
                .MaxBy(w => w.Value)
                .Key;
            // move all those to new route
            newRoute += string.Join(string.Empty, Enumerable.Repeat(highestCostWaypoint, countOfWaypointEntries[highestCostWaypoint]));
            countOfWaypointEntries.Remove(highestCostWaypoint);
            // remove from wayPointCosts
            RemoveNotContainedWaypoints(wayPointCosts, countOfWaypointEntries.Keys);
            currentWayPoint = wayPointCosts[currentWayPoint]
                .MaxBy(w => w.Value)
                .Key;
        } while (countOfWaypointEntries.Count > 1);
        newRoute += string.Join(string.Empty, Enumerable.Repeat(countOfWaypointEntries.First().Key, countOfWaypointEntries.First().Value));
        return newRoute.ToArray();
    }

    private static void RemoveNotContainedWaypoints(Dictionary<char, Dictionary<char, int>> wayPointCosts, Dictionary<char, int>.KeyCollection containedWaypoints)
    {
        foreach (var item in wayPointCosts)
        {
            // keep all where containedWaypoints contains, remove all others
            var toRemove = item.Value.Keys.Except(containedWaypoints);
            foreach (var keyToRemove in toRemove)
            {
                item.Value.Remove(keyToRemove);
            }
        }
    }

    private Dictionary<char, Dictionary<char, int>> GetWaypointCosts()
    {
        var costs = wayPoints.ToDictionary(w => w, _ => new Dictionary<char, int>());
        var wayPointsRaw = wayPoints + wayPoints;
        foreach (var waypoint in wayPoints)
        {
            var lastIndex = wayPointsRaw.LastIndexOf(waypoint);
            var firstIndex = wayPointsRaw.IndexOf(waypoint);
            var wayPointCost = new Dictionary<char, int>();
            for (var index = firstIndex; index < lastIndex; index++)
            {
                var otherWaypoint = wayPointsRaw[index];
                costs[otherWaypoint].Add(waypoint, lastIndex - index);
            }
        }
        return costs;
    }
}