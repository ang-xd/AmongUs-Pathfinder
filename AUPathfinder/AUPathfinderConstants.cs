using Reactor.Utilities.Extensions;
using UnityEngine;

namespace AUPathfinder;

public static class AUPathfinderConstants
{
    public static readonly LayerMask ShipMask = LayerMask.GetMask("Ship");

    public static readonly Sprite DebugSprite = Sprite.Create(Texture2D.whiteTexture,
        new Rect(0, 0, 1, 1),
        new Vector2(0.5f, 0.5f)).DontDestroy().DontUnload();
}