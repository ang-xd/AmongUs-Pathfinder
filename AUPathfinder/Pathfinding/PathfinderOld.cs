/*using System;
using System.Collections.Generic;
using System.Linq;
using AUPathfinder.Pathfinding.Debug;
using AUPathfinder.Pathfinding.Nodes;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace AUPathfinder.Pathfinding;

public static class PathfinderOld
{
    private static GameObject StartDebug;
    private static GameObject EndDebug;

    public static Path CalculatePath(Vector2 start, Vector2 end)
    {
        if (!PathfindingGrid.GridInitialized)
        {
            Logger<AUPathfinderPlugin>.Error($"Attempted to pathfind but no grid has been generated for current map.");
            return null;
        }

        var startTime = DateTime.Now;
        
        var waypoints = new List<Vector2>();
        var foundPath = false;

        path.StartNode.Parent = path.StartNode;

        if (StartDebug)
        {
            StartDebug.gameObject.DestroyImmediate();
        }
        
        if (EndDebug)
        {
            EndDebug.gameObject.DestroyImmediate();
        }

        StartDebug = NodeCircleGenerator.DrawDebugCircle(path.StartNode.WorldPosition, Color.yellow, 20).gameObject;
        EndDebug = NodeCircleGenerator.DrawDebugCircle(path.EndNode.WorldPosition, Color.yellow, 20).gameObject;
        
        Heap<PathfindingNode> uncheckedPositions = new(PathfindingGrid.GridSizeX * PathfindingGrid.GridSizeY);
        HashSet<PathfindingNode> checkedPositions = new();
        
        uncheckedPositions.Add(path.StartNode);

        while (uncheckedPositions.Count > 0)
        {
            var node = uncheckedPositions.RemoveFirst();
            checkedPositions.Add(node);

            if (node == path.EndNode)
            {
                foundPath = true;
                break;
            }

            var neighbours = node.GetNeighbours();
            foreach (var neighbour in neighbours)
            {
                if(neighbour is not { Walkable: true } || checkedPositions.Contains(neighbour)) continue;

                var newMovementCostToNeighbour = node.gCost + GetDistance(node, neighbour) + node.GetCostPenalty(); 

                if (newMovementCostToNeighbour < neighbour.gCost || !uncheckedPositions.Contains(neighbour)) 
                {
                    neighbour.gCost = newMovementCostToNeighbour;
                    neighbour.hCost = GetDistance(neighbour, path.EndNode);
                    neighbour.Parent = node;
						
                    if (!uncheckedPositions.Contains(neighbour))
                        uncheckedPositions.Add(neighbour);
                    else
                        uncheckedPositions.UpdateItem(neighbour);
                }
            }
        }
        
        if (foundPath) {
            
            waypoints.AddRange(RetracePath(path.StartNode,path.EndNode));
            path.Status = PathStatus.Complete;
        }
        else
        {
            path.Status = PathStatus.Failed;
        }

        var timeElapsed = (DateTime.Now - startTime).TotalSeconds;
        Logger<AUPathfinderPlugin>.Info($"[Pathfinder] Generated path in {timeElapsed:F3}s");

        path.Points = waypoints;

        return path;
    }
    
    private static Vector2[] RetracePath(PathfindingNode startNode, PathfindingNode endNode) 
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

    private static int GetDistance(PathfindingNode a, PathfindingNode b)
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

        return baseCost;
    }
}*/