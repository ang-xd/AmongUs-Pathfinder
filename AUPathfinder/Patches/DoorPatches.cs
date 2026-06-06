using AUPathfinder.Pathfinding.Components;
using HarmonyLib;
using Reactor.Utilities;

namespace AUPathfinder.Patches;

[HarmonyPatch]
public static class DoorPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(PlainDoor), nameof(PlainDoor.SetDoorway))]
    [HarmonyPatch(typeof(ManualDoor), nameof(ManualDoor.SetDoorway))]
    public static void SetDoorwayPostfix(SomeKindaDoor __instance, bool open)
    {
        var pathfinding = __instance.gameObject.GetComponentInChildren<DynamicDoorObject>(true);
        if (pathfinding)
        {
            pathfinding.SetWalkable(open);
        }
    }
}