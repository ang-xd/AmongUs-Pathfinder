using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AUPathfinder.Pathfinding.Grid;
using UnityEngine;

namespace AUPathfinder.Pathfinding;

public class PathfindingClient
{
    public bool UpdatePathConsistently { get; set; } = true;
    public bool IncludeDynamicObjects { get; set; } = true;

    public PathfindingClient()
    {
        
    }
}