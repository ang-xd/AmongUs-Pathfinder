using System.Collections.Generic;
using System.Linq;
using AUPathfinder.Pathfinding.Components;
using AUPathfinder.Pathfinding.Grid;
using UnityEngine;

namespace AUPathfinder.Pathfinding;

public static class PathfindingUtils
{
    public static Vector2[] RetracePath(PathfindingNode startNode, PathfindingNode endNode) 
    {
        List<PathfindingNode> path = [];
        var currentNode = endNode;
		
        while (currentNode != startNode) {
            path.Add(currentNode);
            currentNode = currentNode.Parent;
        }

        var waypoints = path.Select(x => x.WorldPosition).Reverse().ToArray();
        return waypoints;
    }

    public static int GetDistance(PathfindingNode a, PathfindingNode b)
    {
        var dstX = Mathf.Abs(a.GridPosition.x - b.GridPosition.x);
        var dstY = Mathf.Abs(a.GridPosition.y - b.GridPosition.y);
        int baseCost;
        if (dstX > dstY)
        {
            baseCost = 14 * dstY + 10 * (dstX - dstY);
        }
        else
        {
            baseCost = 14 * dstX + 10 * (dstY - dstX);
        }

        return baseCost + b.GetCostPenalty();
    }
}