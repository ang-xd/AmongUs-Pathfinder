using System.Collections.Generic;
using UnityEngine;

namespace AUPathfinder.Pathfinding.Debug;

public static class NodeCircleGenerator
{
    public static Transform DebugParent;

    public static LineRenderer LineRend = null;
    public static SpriteRenderer DrawDebugCircle(Vector2 pos, Color color, float scale = 10f)
    {
        var circle = new GameObject();
        circle.transform.SetParent(DebugParent);
        circle.layer = LayerMask.NameToLayer("UI");
        
        var rend = circle.AddComponent<SpriteRenderer>();
        rend.sprite = AUPathfinderConstants.DebugSprite;
        rend.color = color;
        rend.sortingOrder = 200;
        rend.transform.position = pos;
        rend.transform.localScale = Vector3.one * scale;

        return rend;
    }

    public static void UpdateOrCreateLine(Vector3[] points)
    {
        if (LineRend != null)
        {
            LineRend.positionCount = points.Length;
            LineRend.SetPositions(points);
        }
        else
        {
            DrawLine(points, Color.blue);
        }
    }
    public static void DrawLine(Vector3[] points, Color color)
    {
        var lineObj = new GameObject("DebugLine");
        lineObj.layer = LayerMask.NameToLayer("UI");

        var lr = lineObj.AddComponent<LineRenderer>();
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;
        lr.positionCount = points.Length;
        lr.sortingOrder = 300;
        lr.SetPositions(points);
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = color;
        lr.endColor = color;

        LineRend = lr;
    }

}