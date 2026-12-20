using UnityEngine;
using Verse;

namespace AR_PawnShields;

public class ShieldRenderProperties
{
    private readonly Vector3 eastOffset = new(0.3f, -0.017f, -0.3f);
    public readonly bool flipRotation = true;

    private readonly Vector3 northOffset = new(-0.3f, -0.017f, -0.3f);

    public readonly bool renderWhenPeaceful;

    private readonly Vector3 southOffset = new(0.3f, 0.033f, -0.3f);

    private readonly Vector3 westOffset = new(-0.3f, 0.053f, -0.3f);

    public Vector3 OffsetFromRotation(Rot4 rot)
    {
        if (rot == Rot4.North)
        {
            return northOffset;
        }

        if (rot == Rot4.South)
        {
            return southOffset;
        }

        if (rot == Rot4.West)
        {
            return westOffset;
        }

        return !(rot == Rot4.East) ? new Vector3(0f, 0f, 0f) : eastOffset;
    }
}