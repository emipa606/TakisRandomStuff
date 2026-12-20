using Verse;

namespace AR_PawnShields;

public static class ShieldUtility
{
    extension(ThingWithComps thing)
    {
        public CompShield GetCompShield()
        {
            var allComps = thing.AllComps;
            var i = 0;
            for (var count = allComps.Count; i < count; i++)
            {
                if (allComps[i] is CompShield result)
                {
                    return result;
                }
            }

            return null;
        }

        private bool HasCompShield()
        {
            var allComps = thing.AllComps;
            var i = 0;
            for (var count = allComps.Count; i < count; i++)
            {
                if (allComps[i] is CompShield)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public static CompProperties_Shield GetCompShieldProperties(this ThingDef def)
    {
        var comps = def.comps;
        var i = 0;
        for (var count = comps.Count; i < count; i++)
        {
            if (comps[i] is CompProperties_Shield result)
            {
                return result;
            }
        }

        return null;
    }

    public static ShieldPawnGeneratorProperties GetShieldPawnGeneratorProperties(this Def def)
    {
        var modExtensions = def.modExtensions;
        if (modExtensions == null)
        {
            return null;
        }

        var i = 0;
        for (var count = modExtensions.Count; i < count; i++)
        {
            if (modExtensions[i] is ShieldPawnGeneratorProperties result)
            {
                return result;
            }
        }

        return null;
    }

    public static ThingWithComps GetShield(this Pawn pawn)
    {
        return pawn.equipment?.GetShield();
    }

    public static ThingWithComps GetShield(this Pawn_EquipmentTracker eqTracker)
    {
        var allEquipmentListForReading = eqTracker.AllEquipmentListForReading;
        var i = 0;
        for (var count = allEquipmentListForReading.Count; i < count; i++)
        {
            var thingWithComps = allEquipmentListForReading[i];
            if (thingWithComps.HasCompShield())
            {
                return thingWithComps;
            }
        }

        return null;
    }
}