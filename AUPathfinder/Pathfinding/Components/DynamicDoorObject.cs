using System;
using System.Collections.Generic;
using AUPathfinder.Pathfinding.Grid;
using HarmonyLib;
using JetBrains.Annotations;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace AUPathfinder.Pathfinding.Components;

[RegisterInIl2Cpp]
public class DynamicDoorObject(nint ptr) : MonoBehaviour(ptr), IDynamicPathfindingObject
{
    public List<PathfindingNode> Nodes { get; set; } = [];
    public Collider2D[] Colliders { get; set; } = [];
    public bool Walkable { get; set; } = false;
    public SomeKindaDoor Door { get; set; }
    public PlainDoor PlainDoor { get; set; }
    public ManualDoor ManualDoor { get; set; }

    private void Awake()
    {
        Door = gameObject.GetComponent<SomeKindaDoor>();
        
        PlainDoor = Door.TryCast<PlainDoor>();
        ManualDoor = Door.TryCast<ManualDoor>();

        if (PlainDoor)
        {
            SetWalkable(PlainDoor.Open);
            Colliders = [ PlainDoor.myCollider, PlainDoor.shadowCollider];
        }
        else if (ManualDoor)
        {
            SetWalkable(ManualDoor.Opening);
            Colliders = [ ManualDoor.myCollider, ManualDoor.shadowCollider];
        }
        
        Colliders.Do(x => x.isTrigger = true);
    }

    public void AddNode(PathfindingNode node)
    {
        node.SetWalkable(Walkable);
        Nodes.Add(node);
    }

    public void AfterGridGeneration()
    {
        var open = false;

        if (PlainDoor)
        {
            open = PlainDoor.Open;
        }
        else if (ManualDoor)
        {
            open = ManualDoor.Opening;
        }

        Colliders[0].isTrigger = open;
        Colliders[1].isTrigger = false;
    }

    public void SetWalkable(bool walkable)
    {
        Walkable = walkable;
        Nodes.Do(x => x.SetWalkable(walkable));
    }
}