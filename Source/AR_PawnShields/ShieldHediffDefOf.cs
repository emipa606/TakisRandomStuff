using RimWorld;
using Verse;

namespace AR_PawnShields;

[DefOf]
public static class ShieldHediffDefOf
{
    // Keep this separate from JecsTools' fatigue hediff when both mods are active.
    public static HediffDef TRS_ShieldFatigue;

    static ShieldHediffDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(ShieldHediffDefOf));
    }
}