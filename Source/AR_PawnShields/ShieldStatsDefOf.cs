using RimWorld;

namespace AR_PawnShields;

[DefOf]
public static class ShieldStatsDefOf
{
    // These names are distinct from JecsTools so both mods can be loaded together.
    public static StatCategoryDef TRS_Shield;

    public static StatDef TRS_Shield_BaseMeleeBlockChance;

    public static StatDef TRS_Shield_BaseRangedBlockChance;

    public static StatDef TRS_Shield_DamageAbsorbed;

    public static StatDef TRS_MeleeShieldBlockChance;

    public static StatDef TRS_RangedShieldBlockChance;

    static ShieldStatsDefOf()
    {
        DefOfHelper.EnsureInitializedInCtor(typeof(ShieldStatsDefOf));
    }
}