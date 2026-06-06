using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using AUPathfinder.Pathfinding.Debug;
using AUPathfinder.Pathfinding.Grid;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace AUPathfinder.Pathfinding;

public class Path
{
    public PathStatus Status { get; private set; }
    public PathfindingNode StartNode { get; private set; }
    public PathfindingNode EndNode { get; private set; }

    private List<Vector2> _points;
    private GameObject _startDebug;
    private GameObject _endDebug;
    
    private Path(PathfindingNode startNode, PathfindingNode endNode)
    {
        StartNode = startNode;
        EndNode = endNode;
        CalculatePath();
    }

    private Path(Vector2 startPoint, Vector2 endPoint)
    {
        StartNode = PathfindingGrid.GetClosestNode(startPoint);
        EndNode = PathfindingGrid.GetClosestNode(endPoint);
        CalculatePath();
    }

    public List<Vector2> GetPoints() => _points;
    public void CalculatePath()
    {
        if (!PathfindingGrid.GridInitialized)
        {
            Logger<AUPathfinderPlugin>.Error($"Attempted to pathfind but no grid has been generated for current map.");
        }   
        
        var startTime = DateTime.Now;

        Status = PathStatus.InProgress;
        _points = [];
        StartNode.Parent = StartNode;

        if (_startDebug) _startDebug.gameObject.DestroyImmediate();
        if (_endDebug) _endDebug.gameObject.DestroyImmediate();

        _startDebug = NodeCircleGenerator.DrawDebugCircle(StartNode.WorldPosition, Color.yellow, 20).gameObject;
        _endDebug = NodeCircleGenerator.DrawDebugCircle(EndNode.WorldPosition, Color.yellow, 20).gameObject;
        
        Heap<PathfindingNode> uncheckedPositions = new(PathfindingGrid.GridSizeX * PathfindingGrid.GridSizeY);
        HashSet<PathfindingNode> checkedPositions = [];
        
        uncheckedPositions.Add(StartNode);

        while (uncheckedPositions.Count > 0)
        {
            var node = uncheckedPositions.RemoveFirst();
            checkedPositions.Add(node);

            if (node == EndNode)
            {
                Status = PathStatus.Complete;
                break;
            }

            var neighbours = node.GetNeighbours();
            foreach (var neighbour in neighbours)
            {
                if(neighbour is not { Walkable: true } || checkedPositions.Contains(neighbour)) continue;

                var newMovementCostToNeighbour = node.gCost + PathfindingUtils.GetDistance(node, neighbour);

                if (newMovementCostToNeighbour < neighbour.gCost || !uncheckedPositions.Contains(neighbour)) 
                {
                    neighbour.gCost = newMovementCostToNeighbour;
                    neighbour.hCost = PathfindingUtils.GetDistance(neighbour, EndNode);
                    neighbour.Parent = node;
						
                    if (!uncheckedPositions.Contains(neighbour))
                        uncheckedPositions.Add(neighbour);
                    else
                        uncheckedPositions.UpdateItem(neighbour);
                }
            }
        }
        
        if (Status == PathStatus.Complete) 
        {
            _points.AddRange(PathfindingUtils.RetracePath(StartNode, EndNode));
        }
        else
        {
            Status = PathStatus.Failed;
        }

        var timeElapsed = (DateTime.Now - startTime).TotalSeconds;
        Logger<AUPathfinderPlugin>.Info($"[Pathfinder] Generated path in {timeElapsed:F3}s");
    }
}

public enum PathStatus
{
    Complete,
    InProgress,
    Failed
}