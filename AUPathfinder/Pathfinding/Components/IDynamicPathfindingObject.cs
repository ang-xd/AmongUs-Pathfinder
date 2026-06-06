using System.Collections.Generic;
using AUPathfinder.Pathfinding.Grid;
using UnityEngine;

namespace AUPathfinder.Pathfinding.Components;

public interface IDynamicPathfindingObject
{
    List<PathfindingNode> Nodes { get; set; }
    Collider2D[] Colliders { get; set; }
    bool Walkable { get; set; }
    
    void SetWalkable(bool walkable);
    void AddNode(PathfindingNode node);
    void AfterGridGeneration();
}