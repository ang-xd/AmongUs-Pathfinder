using System.Collections.Generic;
using System.Linq;
using AUPathfinder.Pathfinding.Debug;
using UnityEngine;

namespace AUPathfinder.Pathfinding.Grid;

public class PathfindingNode : IHeapItem<PathfindingNode>
{
    public Vector2 WorldPosition;
    public Vector2Int GridPosition;
    public bool Walkable { get; private set; }

    public int gCost, hCost, heapIndex;

    public PathfindingNode Parent;

    private SpriteRenderer _rend;

    public PathfindingNode(Vector2 worldPosition, Vector2Int gridPosition, bool walkable)
    {
        WorldPosition = worldPosition;
        GridPosition = gridPosition;
        Walkable = walkable;
        
        _rend = NodeCircleGenerator.DrawDebugCircle(WorldPosition, walkable ? Color.green : Color.red);
    }

    public void SetWalkable(bool value)
    {
        Walkable = value;
        _rend.color = Walkable ? Color.green : Color.red;
    }

    public List<PathfindingNode> GetNeighbours(bool includeDiagonals = true, int depth = 1)
    {
        var neighbours = new List<PathfindingNode>();

        for (var x = -depth; x <= depth; x++)
        {
            for (var y = -depth; y <= depth; y++)
            {
                if (x == 0 && y == 0)
                    continue;

                if (!includeDiagonals && Mathf.Abs(x) + Mathf.Abs(y) > 1)
                    continue;

                int checkX = GridPosition.x + x;
                int checkY = GridPosition.y + y;

                if (checkX >= 0 && checkX < PathfindingGrid.GridSizeX && checkY >= 0 && checkY < PathfindingGrid.GridSizeY)
                {
                    neighbours.Add(PathfindingGrid.Grid[checkX, checkY]);
                }
            }
        }

        return neighbours;
    }


    public int GetCostPenalty()
    {
        var neighbours4Dir = GetNeighbours(false);

        var fourDirPenalty = neighbours4Dir.Count(x => !x.Walkable) * 75;
        return fourDirPenalty;
    }

    public int fCost {
        get {
            return gCost + hCost;
        }
    }

    public int HeapIndex {
        get {
            return heapIndex;
        }
        set {
            heapIndex = value;
        }
    }

    public int CompareTo(PathfindingNode nodeToCompare) {
        int compare = fCost.CompareTo(nodeToCompare.fCost);
        if (compare == 0) {
            compare = hCost.CompareTo(nodeToCompare.hCost);
        }
        return -compare;
    }
}