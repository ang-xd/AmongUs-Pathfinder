using System.Collections;
using AUPathfinder.Pathfinding.Debug;
using AUPathfinder.Pathfinding.Grid;
using HarmonyLib;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace AUPathfinder.Patches;

[HarmonyPatch]
public static class ShipStatusPatch
{
    // Begin graph generation
    [HarmonyPostfix]
    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.Start))]
    public static void ShipStatusPostfix(ShipStatus __instance)
    {
        Coroutines.Start(PathfindingGrid.GenerateGrid(__instance));
    }

    // Reset debug stuff and graph
    [HarmonyPrefix]
    [HarmonyPatch(typeof(ShipStatus), nameof(ShipStatus.OnDestroy))]
    public static void ShipStatusOnDestroyPostfix(ShipStatus __instance)
    {
        NodeCircleGenerator.DebugParent.DestroyChildren();
        if(NodeCircleGenerator.LineRend) NodeCircleGenerator.LineRend.gameObject.DestroyImmediate();

        KeyboardPatch._zooming = false;
        KeyboardPatch._pathfinding = false;
    }
}