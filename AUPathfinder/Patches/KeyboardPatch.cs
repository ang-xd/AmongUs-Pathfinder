using System.Collections;
using System.Collections.Generic;
using System.Linq;
using AUPathfinder.Pathfinding.Grid;
using HarmonyLib;
using Reactor.Utilities;
using Reactor.Utilities.Extensions;
using UnityEngine;

namespace AUPathfinder.Pathfinding.Debug;

[HarmonyPatch]
public static class KeyboardPatch
{
    public static bool _zooming = false;
    public static bool _pathfinding = false;

    [HarmonyPostfix]
    [HarmonyPatch(typeof(KeyboardJoystick), nameof(KeyboardJoystick.HandleHud))]
    public static void JoystickPatch(KeyboardJoystick __instance)
    {
        if (Input.GetKeyDown(KeyCode.F2))
        {
            var path = new Path(ShipStatus.Instance.MeetingSpawnCenter,
                ShipStatus.Instance.AllVents.Random().transform.position);

            if (path.Status == PathStatus.Complete)
            {
                var points = path.GetPoints();
            }
        }

        if (Input.GetKeyDown(KeyCode.F5))
        {
            NodeCircleGenerator.DebugParent.gameObject.SetActive(!NodeCircleGenerator.DebugParent.gameObject.activeSelf);
        }

        if (Input.GetKeyDown(KeyCode.F3))
        {
            _zooming = !_zooming;

            if (!_zooming)
            {
                HudManager.Instance.ShadowQuad.gameObject.SetActive(false);
                ZoomToAmount(14);
            }
            else
            {
                HudManager.Instance.ShadowQuad.gameObject.SetActive(true);
                ZoomToAmount(3);
            }
        }
    }

    public static IEnumerator TestDummyWalk()
    {
        PlayerControl.LocalPlayer.moveable = false;
        /*var tasks = new Queue<PlayerTask>(PlayerControl.LocalPlayer.myTasks.ToArray());
        while (tasks.Count > 0)
        {
            var task = tasks.Dequeue();
            var path = Pathfinder.CalculatePath(PlayerControl.LocalPlayer.transform.position, task.FindConsoles().ToArray().Random().transform.position);

            foreach (var point in path)
            {
                yield return PlayerControl.LocalPlayer.MyPhysics.WalkPlayerTo(point, tolerance: 0.045f, speedMul: 2f);
                NodeCircleGenerator.UpdateOrCreateLine(path.Select(x => (Vector3)x).ToArray());
            }

            yield return new WaitForSeconds(0.3f);
            task.Complete();
            yield return new WaitForSeconds(0.3f);
        }*/
        
        PlayerControl.LocalPlayer.moveable = true;
        NodeCircleGenerator.LineRend.gameObject.DestroyImmediate();
        /*var dummies = new Queue<Transform>(ShipStatus.Instance.DummyLocations.ToList());
        while (dummies.Count > 0)
        {
            var dummy = dummies.Dequeue();
            var path = Pathfinder.CalculatePath(PlayerControl.LocalPlayer.transform.position, dummy.position);

            foreach (var point in path)
            {
                yield return PlayerControl.LocalPlayer.MyPhysics.WalkPlayerTo(point, tolerance: 0.07f, speedMul: 2f);
                NodeCircleGenerator.UpdateOrCreateLine(path.Select(x => (Vector3)x).ToArray());
            }

            PlayerControl.LocalPlayer.moveable = true;
            NodeCircleGenerator.LineRend.gameObject.DestroyImmediate();
        }*/
        yield return null;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(HudManager), nameof(HudManager.Update))]
    public static void UpdatePatch()
    {
        if (!PathfindingGrid.GridInitialized || !_pathfinding) return;
    }


    public static void ZoomToAmount(float amount)
    {
        Camera.main!.orthographicSize = amount;
        ResolutionManager.ResolutionChanged.Invoke((float)Screen.width / Screen.height, Screen.width, Screen.height, Screen.fullScreen);
        foreach (var cam in Camera.allCameras) cam.orthographicSize = Camera.main.orthographicSize;
    }
}