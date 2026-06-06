using System;
using System.Collections.Generic;
using AUPathfinder.Pathfinding.Grid;
using HarmonyLib;
using JetBrains.Annotations;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace AUPathfinder.Pathfinding.Components;

[RegisterInIl2Cpp]
public class DynamicLadderObject(nint ptr) : MonoBehaviour(ptr), IDynamicPathfindingObject
{
    public List<PathfindingNode> Nodes { get; set; } = [];
    public Collider2D[] Colliders { get; set; } = [];
    public bool Walkable { get; set; } = true;
    public Ladder Ladder { get; set; }

    private void Awake()
    {
        Ladder = gameObject.GetComponent<Ladder>();
        Colliders = gameObject.GetComponents<Collider2D>();
    }

    private void Update()
    {
        SetWalkable(!Ladder.IsCoolingDown());
    }

    public void AddNode(PathfindingNode node)
    {
        node.SetWalkable(Walkable);
        Nodes.Add(node);
    }

    public void AfterGridGeneration() {}

    public void SetWalkable(bool walkable)
    {
        Walkable = walkable;
        Nodes.Do(x => x.SetWalkable(walkable));
    }
}