using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AUPathfinder.Pathfinding.Components;
using AUPathfinder.Pathfinding.Debug;
using HarmonyLib;
using Reactor.Utilities;
using UnityEngine;

namespace AUPathfinder.Pathfinding.Grid;

public static class PathfindingGrid
{
    public static int GridSizeX, GridSizeY;
    public static float NodeRadius = 0.15f;
    public static float NodeDiameter = NodeRadius * 2;
    public static Bounds MapBounds;

    public static bool GridInitialized;
    public static PathfindingNode[,] Grid;
    public static Vector2 GridOrigin;

    public static Dictionary<int, IDynamicPathfindingObject> DynamicPathfindingObjects;

    public static IEnumerator GenerateGrid(ShipStatus map)
    {
        yield return null;

        DynamicPathfindingObjects = [];

        var doors = map.transform.GetComponentsInChildren<SomeKindaDoor>(true);
        foreach (var door in doors)
        {
            var comp = door.gameObject.AddComponent<DynamicDoorObject>();

            Collider2D doorCollider = null;
            Collider2D shadowCollider = null;

            if (comp.PlainDoor)
            {
                doorCollider = comp.PlainDoor.myCollider;
                shadowCollider = comp.PlainDoor.shadowCollider;
            }
            else if (comp.ManualDoor)
            {
                doorCollider = comp.ManualDoor.myCollider;
                shadowCollider = comp.ManualDoor.shadowCollider;
            }

            var colliderId = doorCollider != null ? doorCollider.GetInstanceID() : -1;
            var shadowId = shadowCollider != null ? shadowCollider.GetInstanceID() : -1;
            
            if(colliderId != -1) DynamicPathfindingObjects[colliderId] = comp;
            if(shadowId != -1) DynamicPathfindingObjects[shadowId] = comp;
        }

        var ladders = map.Ladders;
        foreach (var ladder in ladders)
        {
            var dynamicLadder = ladder.gameObject.AddComponent<DynamicLadderObject>();
            dynamicLadder.Colliders.Do(x => DynamicPathfindingObjects[x.GetInstanceID()] = dynamicLadder);
        }

        yield return null;

        Logger<AUPathfinderPlugin>.Info("[Grid Generation] Generating grid.");

        var startTime = DateTime.Now;

        GridInitialized = true;

        NodeCircleGenerator.DebugParent = new GameObject("Debug").transform;
        NodeCircleGenerator.DebugParent.gameObject.SetActive(false);

        MapBounds = CreateMapBounds(map);

        GridSizeX = Mathf.RoundToInt(MapBounds.size.x / NodeDiameter);
        GridSizeY = Mathf.RoundToInt(MapBounds.size.y / NodeDiameter);

        Grid = new PathfindingNode[GridSizeX, GridSizeY];

        GridOrigin = MapBounds.min;

        for (var x = 0; x < GridSizeX; x++)
        {
            for (var y = 0; y < GridSizeY; y++)
            {
                var worldPoint = GridOrigin
                                 + Vector2.right * (x * NodeDiameter + NodeRadius)
                                 + Vector2.up * (y * NodeDiameter + NodeRadius);

                var node = new PathfindingNode(worldPoint, new Vector2Int(x, y), IsNodeWalkable(worldPoint));
                Grid[x, y] = node;

                var isDynamic = IsDynamicObject(worldPoint, out var dynamicObject);
                if (isDynamic && dynamicObject is DynamicLadderObject)
                {
                    dynamicObject.AddNode(node);
                    continue;
                }

                if(!node.Walkable) continue;

                if (isDynamic) dynamicObject.AddNode(node);
            }
        }

        Logger<AUPathfinderPlugin>.Info($"[Grid Generation] Running interior floodfill to ensure pathfinding accuracy.");
        yield return RunInteriorFloodfill(map);
        
        var duration = DateTime.Now - startTime;
        Logger<AUPathfinderPlugin>.Info($"[Grid Generation] Completed! Total time: {duration.TotalSeconds:F3}s");

        foreach (var dynamicObject in DynamicPathfindingObjects.Distinct().ToList())
        {
            dynamicObject.Value.AfterGridGeneration();
        }

        yield return null;
    }

    private static IEnumerator RunInteriorFloodfill(ShipStatus map)
    {
        var startTime = DateTime.Now;
        var position = map.TryCast<AirshipStatus>() ? new Vector2(-0.66f, -0.5f) : map.InitialSpawnCenter; // scuffed until i add ladder compatibility
        var closestWalkablePoint = GetClosestNode(position);

        Queue<PathfindingNode> uncheckedPositions = [];
        HashSet<PathfindingNode> checkedPositions = [];
    
        uncheckedPositions.Enqueue(closestWalkablePoint);
        
        var newGrid = new PathfindingNode[GridSizeX, GridSizeY];

        while (uncheckedPositions.Count > 0)
        {
            var node = uncheckedPositions.Dequeue();
        
            if (!checkedPositions.Add(node)) continue;

            if (!IsNodeWalkable(node.WorldPosition))
            {
                continue;
            }

            newGrid[node.GridPosition.x, node.GridPosition.y] = node;

            var neighbours = node.GetNeighbours(false);
            foreach (var neighbor in neighbours.Where(neighbor => neighbor != null && !checkedPositions.Contains(neighbor)))
            {
                uncheckedPositions.Enqueue(neighbor);
            }
        }
        
        Logger<AUPathfinderPlugin>.Info($"[Grid Generation] Removing exterior nodes from the grid.");

        for (var x = 0; x < GridSizeX; x++)
        {
            for (var y = 0; y < GridSizeY; y++)
            {
                if (newGrid[x, y] == null || !newGrid[x, y].Walkable)
                {
                    Grid[x, y].SetWalkable(false);
                }
                else if (!Grid[x, y].Walkable)
                {
                    Grid[x, y].SetWalkable(true);
                }
            }
        }

        
        var duration = DateTime.Now - startTime;
        Logger<AUPathfinderPlugin>.Info($"[Grid Generation] Interior flood fill completed in {duration.TotalSeconds:F3}s");

        yield return null;
    }


    private static Vector2Int GetGridPosFromWorld(Vector2 worldPos)
    {
        var percentX = Mathf.Clamp01((worldPos.x - GridOrigin.x) / (GridSizeX * NodeDiameter));
        var percentY = Mathf.Clamp01((worldPos.y - GridOrigin.y) / (GridSizeY * NodeDiameter));

        var x = Mathf.FloorToInt(GridSizeX * percentX);
        var y = Mathf.FloorToInt(GridSizeY * percentY);

        return new Vector2Int(x, y);
    }

    public static PathfindingNode GetClosestNode(Vector2 worldPos)
    {
        var firstTry = GetNodeFromWorldPos(worldPos);
        return firstTry is { Walkable: true } ? firstTry : ClosestWalkableNode(firstTry.GridPosition);
    }

    private static PathfindingNode GetNodeFromWorldPos(Vector2 worldPos)
    {
        var nodePos = GetGridPosFromWorld(worldPos);

        if (InBounds(nodePos.x, nodePos.y)) return Grid[nodePos.x, nodePos.y];

        Logger<AUPathfinderPlugin>.Error($"[Pathfinder] Could not find node with X: {worldPos.x} and Y: {worldPos.y}");
        return null;

    }

    private static PathfindingNode ClosestWalkableNode(Vector2Int gridPos)
    {
        var maxRadius = Mathf.Max(GridSizeX, GridSizeY) / 2;
        for (var i = 1; i < maxRadius; i++) 
        {
            var walkableNode = FindWalkableInRadius (gridPos.x, gridPos.y, i);

            if (walkableNode != null) 
            {
                return walkableNode;
            }
        }
        return null;
    }

    private static PathfindingNode FindWalkableInRadius(int centreX, int centreY, int radius) 
    {
        for (var i = -radius; i <= radius; i++) {
            var verticalSearchX = i + centreX;
            var horizontalSearchY = i + centreY;

            if (InBounds(verticalSearchX, centreY + radius)) {
                if (Grid[verticalSearchX, centreY + radius].Walkable) {
                    return Grid[verticalSearchX, centreY + radius];
                }
            }

            if (InBounds(verticalSearchX, centreY - radius)) {
                if (Grid[verticalSearchX, centreY - radius].Walkable) {
                    return Grid[verticalSearchX, centreY - radius];
                }
            }
        
            if (InBounds(centreX + radius, horizontalSearchY)) {
                if (Grid[centreX + radius, horizontalSearchY].Walkable) {
                    return Grid[centreX + radius, horizontalSearchY];
                }
            }

            if (InBounds(centreX - radius, horizontalSearchY)) {
                if (Grid[centreX - radius, horizontalSearchY].Walkable) {
                    return Grid[centreX - radius, horizontalSearchY];
                }
            }
        }
        return null;
    }

    private static bool IsDynamicObject(Vector2 worldPos, out IDynamicPathfindingObject dynamicObject)
    {
        var results = Physics2D.OverlapCircleAll(worldPos, NodeRadius, ~0);
        
        foreach (var result in results)
        {
            if (result == null) continue;
            
            var instanceId = result.GetInstanceID();
            
            if (DynamicPathfindingObjects.TryGetValue(instanceId, out dynamicObject))
            {
                return true;
            }
        }

        dynamicObject = null;
        return false;
    }
    private static bool IsNodeWalkable(Vector2 worldPos)
    {
        if (IsDynamicObject(worldPos, out var dynamicObject) && dynamicObject is DynamicLadderObject) return true;

        var results = Physics2D.OverlapCircleAll(worldPos, NodeRadius, ~0);

        var walkable = !results.Any(x => !x.isTrigger);
        return walkable;
    }

    private static bool InBounds(int x, int y) 
    {
        return x >= 0 && x < GridSizeX && y >= 0 && y < GridSizeY;
    }
    
    private static Bounds CreateMapBounds(ShipStatus map)
    {
        var colliders = map.GetComponentsInChildren<Collider2D>(true);
        var filteredColliders = colliders.Where(x => x.gameObject.layer == LayerMask.NameToLayer("Ship")).ToArray();

        var mapBounds = filteredColliders.First().bounds;
        filteredColliders.Do(x => mapBounds.Encapsulate(x.bounds));

        return mapBounds;
    }
}
