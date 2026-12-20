using HarmonyLib;
using Verse;

namespace AR_PawnShields;

[HarmonyPatch(typeof(PawnRenderer), "RenderPawnAt")]
public static class PawnRenderer_RenderPawnAt
{
    public static void Postfix(Pawn ___pawn)
    {
        var shield = ___pawn.GetShield();
        shield?.GetCompShield().RenderShield(shield, ___pawn);
    }
}