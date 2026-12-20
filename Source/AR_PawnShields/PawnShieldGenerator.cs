using System.Collections.Generic;
using RimWorld;
using Verse;

namespace AR_PawnShields;

public static class PawnShieldGenerator
{
    private const float WeaponSelectFactor_NobleByIdeo = 100f;

    private const float WeaponSelectFactor_DespisedByIdeo = 0.001f;

    private static List<ThingStuffPair> allShieldPairs;

    private static readonly List<ThingStuffPair> workingShields = [];

    public static void TryGenerateShieldFor(Pawn pawn, PawnGenerationRequest request)
    {
        workingShields.Clear();
        var shieldPawnGeneratorProperties = request.KindDef.GetShieldPawnGeneratorProperties();
        if (shieldPawnGeneratorProperties == null || shieldPawnGeneratorProperties.shieldTags.NullOrEmpty() ||
            !pawn.RaceProps.ToolUser || !pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation) ||
            pawn.WorkTagIsDisabled(WorkTags.Violent))
        {
            return;
        }

        var shieldMoney = shieldPawnGeneratorProperties.shieldMoney;
        var randomInRange = shieldMoney.RandomInRange;
        foreach (var w in allShieldPairs)
        {
            if (w.Price <= randomInRange && !w.thing.weaponTags.NullOrEmpty() &&
                shieldPawnGeneratorProperties.shieldTags.Any(tag => w.thing.weaponTags.Contains(tag)) &&
                (!w.thing.IsRangedWeapon || !pawn.WorkTagIsDisabled(WorkTags.Shooting)) &&
                (w.thing.generateAllowChance >= 1f || Rand.ChanceSeeded(w.thing.generateAllowChance,
                    pawn.thingIDNumber ^ w.thing.shortHash ^ 0x1B3B648)))
            {
                workingShields.Add(w);
            }
        }

        if (workingShields.Count == 0)
        {
            return;
        }

        if (workingShields.TryRandomElementByWeight(
                pair => pair.Commonality * pair.Price * getWeaponCommonalityFromIdeo(pawn, pair), out var result))
        {
            var thingWithComps = (ThingWithComps)ThingMaker.MakeThing(result.thing, result.stuff);
            PawnGenerator.PostProcessGeneratedGear(thingWithComps, pawn);
            var compShield = thingWithComps.GetCompShield();
            if (compShield != null && pawn.Ideo != null)
            {
                compShield.parent.StyleDef = pawn.Ideo.GetStyleFor(thingWithComps.def);
            }

            var num = request.BiocodeWeaponChance > 0f ? request.BiocodeWeaponChance : pawn.kindDef.biocodeWeaponChance;
            if (Rand.Value < num)
            {
                biocodeForPawn(pawn, thingWithComps);
            }

            pawn.equipment.AddEquipment(thingWithComps);
        }

        workingShields.Clear();
    }

    private static float getWeaponCommonalityFromIdeo(Pawn pawn, ThingStuffPair pair)
    {
        if (pawn.Ideo == null)
        {
            return 1f;
        }

        return pawn.Ideo.GetDispositionForWeapon(pair.thing) switch
        {
            IdeoWeaponDisposition.Noble => 100f,
            IdeoWeaponDisposition.Despised => 0.001f,
            _ => 1f
        };
    }

    private static void biocodeForPawn(Pawn pawn, ThingWithComps thingWithComps)
    {
        var allComps = thingWithComps.AllComps;
        var i = 0;
        for (var count = allComps.Count; i < count; i++)
        {
            if (allComps[i] is CompBiocodable compBiocodable)
            {
                compBiocodable.CodeFor(pawn);
            }
        }
    }

    public static void Reset()
    {
        allShieldPairs = ThingStuffPair.AllWith(isShield);
        foreach (var item in DefDatabase<ThingDef>.AllDefsListForReading)
        {
            if (!isShield(item))
            {
                continue;
            }

            var num = 0f;
            foreach (var allShieldPair in allShieldPairs)
            {
                if (allShieldPair.thing == item)
                {
                    num += allShieldPair.Commonality;
                }
            }

            if (num == 0f)
            {
                continue;
            }

            var num2 = item.generateCommonality / num;
            if (num2 == 1f)
            {
                continue;
            }

            for (var i = 0; i < allShieldPairs.Count; i++)
            {
                var thingStuffPair = allShieldPairs[i];
                if (thingStuffPair.thing == item)
                {
                    allShieldPairs[i] = new ThingStuffPair(thingStuffPair.thing, thingStuffPair.stuff,
                        thingStuffPair.commonalityMultiplier * num2);
                }
            }
        }

        return;

        static bool isShield(ThingDef td)
        {
            return td.equipmentType != EquipmentType.Primary && td.HasComp(typeof(CompShield));
        }
    }
}