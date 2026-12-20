using System.Text;
using HarmonyLib;
using RimWorld;
using Verse;

namespace AR_PawnShields;

[HarmonyPatch(typeof(StatWorker), nameof(StatWorker.GetOffsetsAndFactorsExplanation))]
public static class StatWorker_GetExplanationUnfinalized
{
    public static void Postfix(StatRequest req, StringBuilder sb, StatDef ___stat)
    {
        if (req.Thing is Pawn { equipment: not null } pawn)
        {
            HarmonyPatches.StatWorkerInjection_BuildShieldString(sb, pawn.equipment, ___stat);
        }
    }
}