using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace AR_PawnShields;

public class CompProperties_Shield : CompProperties
{
    public readonly bool canBeAutoDiscarded = true;

    public readonly bool canBlockMelee = true;

    public readonly bool canBlockRanged = true;

    public readonly float damageToFatigueFactor = 0.05f;

    public readonly SoundDef defaultSound;

    public readonly float healthAutoDiscardThreshold = 0.19f;

    [Obsolete("use the Shield_BaseMeleeBlockChance stat")]
    private readonly float meleeBlockChanceFactor = 1f;

    [Obsolete("use the Shield_BaseRangedBlockChance stat")]
    private readonly float rangedBlockChanceFactor = 0.5f;

    public readonly ShieldRenderProperties renderProperties = new();

    public readonly bool shieldTakeDamage = true;

    [Obsolete("use the Shield_DamageAbsorbed stat")]
    private readonly float shieldTakeDamageFactor = 0.8f;

    private readonly List<StuffedSound> sounds = [];

    [Unsaved] public readonly Dictionary<StuffCategoryDef, SoundDef> stuffedSounds = new();

    public readonly bool useColoredVersion = true;

    public readonly bool useFatigue;

    public GraphicData wieldedGraphic;

    public CompProperties_Shield()
    {
        compClass = typeof(CompShield);
    }

    public override IEnumerable<StatDrawEntry> SpecialDisplayStats(StatRequest req)
    {
        yield return GetStatDrawEntry("TRS_ShieldHitPointAutoDiscardThreshold", canBeAutoDiscarded,
            healthAutoDiscardThreshold, 2);
        yield return GetStatDrawEntry("TRS_ShieldDamageToFatigueFactor", useFatigue, damageToFatigueFactor, 1);
    }

    private static StatDrawEntry GetStatDrawEntry(string baseKey, bool enabled, float value,
        int displayPriorityWithinCategory)
    {
        var text = (enabled ? value : 0f).ToStringPercent();
        var text2 = string.Format("{0}\n\n{1}: {2}", (baseKey + "Ex").Translate(), "StatsReport_FinalValue".Translate(),
            text);
        if (!enabled)
        {
            text2 += $" ({(baseKey + "Never").Translate()})";
        }

        return new StatDrawEntry(ShieldStatsDefOf.TRS_Shield, baseKey.Translate(), text, text2,
            displayPriorityWithinCategory);
    }

    public override void ResolveReferences(ThingDef parentDef)
    {
        base.ResolveReferences(parentDef);
        if (sounds != null)
        {
            foreach (var sound in sounds)
            {
                stuffedSounds[sound.stuffCategory] = sound.sound;
            }
        }

        SetDefaultStatBaseValue(parentDef, ShieldStatsDefOf.TRS_Shield_DamageAbsorbed, shieldTakeDamageFactor);
        SetDefaultStatBaseValue(parentDef, ShieldStatsDefOf.TRS_Shield_BaseMeleeBlockChance,
            Mathf.Min(meleeBlockChanceFactor, 1f));
        SetDefaultStatBaseValue(parentDef, ShieldStatsDefOf.TRS_Shield_BaseRangedBlockChance,
            Mathf.Min(rangedBlockChanceFactor, 1f));
    }

    private static void SetDefaultStatBaseValue(ThingDef parentDef, StatDef statDef, float defaultBaseValue)
    {
        if (!parentDef.StatBaseDefined(statDef))
        {
            parentDef.SetStatBaseValue(statDef, defaultBaseValue);
        }
    }
}