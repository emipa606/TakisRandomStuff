using HarmonyLib;
using RimWorld;
using Verse;
using Verse.Sound;

namespace AR_PawnShields;

[HarmonyPatch(typeof(Pawn_HealthTracker), "PreApplyDamage")]
public static class Pawn_HealthTracker_PreApplyDamage
{
    public static bool Prefix(Pawn ___pawn, ref DamageInfo dinfo, out bool absorbed)
    {
        absorbed = false;
        if (___pawn == null)
        {
            return true;
        }

        var shield = ___pawn.GetShield();
        if (shield == null)
        {
            return true;
        }

        var compShield = shield.GetCompShield();
        var soundDef = compShield.BlockSound ?? compShield.ShieldProps.defaultSound;
        var flag = false;
        if (compShield.ShieldProps.canBlockRanged && dinfo.Instigator != null &&
            !dinfo.Instigator.Position.AdjacentTo8WayOrInside(___pawn.Position) || dinfo.Def.isExplosive)
        {
            absorbed = compShield.AbsorbDamage(___pawn, dinfo, true);
            if (absorbed)
            {
                soundDef?.PlayOneShot(___pawn);
            }

            if (compShield.IsBroken)
            {
                flag = true;
            }
        }
        else if (compShield.ShieldProps.canBlockMelee && dinfo.Instigator != null &&
                 dinfo.Instigator.Position.AdjacentTo8WayOrInside(___pawn.Position))
        {
            absorbed = compShield.AbsorbDamage(___pawn, dinfo, false);
            if (absorbed)
            {
                soundDef?.PlayOneShot(___pawn);
            }

            if (compShield.IsBroken)
            {
                flag = true;
            }
        }

        if (absorbed)
        {
            var blockedDamage = new DamageInfo(dinfo);
            blockedDamage.SetAmount(0f);
            ___pawn.mindState?.Notify_DamageTaken(blockedDamage);
        }

        if (compShield.ShieldProps.useFatigue)
        {
            var firstHediffOfDef = ___pawn.health.hediffSet.GetFirstHediffOfDef(ShieldHediffDefOf.TRS_ShieldFatigue);
            if (firstHediffOfDef != null && firstHediffOfDef.Severity >= firstHediffOfDef.def.maxSeverity)
            {
                flag = true;
            }
        }

        if (!compShield.ShieldProps.canBeAutoDiscarded || !flag)
        {
            return !absorbed;
        }

        if (___pawn.equipment.TryDropEquipment(shield, out var resultingEq, ___pawn.Position))
        {
            resultingEq?.SetForbidden(false);
        }
        else
        {
            Log.Error($"{___pawn} couldn't discard shield {shield}");
        }

        return !absorbed;
    }
}