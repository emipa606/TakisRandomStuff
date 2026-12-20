using System;
using System.Reflection;
using System.Text;
using HarmonyLib;
using RimWorld;
using Verse;

namespace AR_PawnShields;

[StaticConstructorOnStartup]
public static class HarmonyPatches
{
    public static readonly FieldInfo pawnEquipmentField;

    public static readonly FieldInfo statWorkerStatField;

    private static readonly Func<ThingDef, StatDef, bool> GearAffectsStats;

    private static readonly Func<Thing, StatDef, string> InfoTextLineFromGear;

    static HarmonyPatches()
    {
        pawnEquipmentField = AccessTools.Field(typeof(Pawn), "equipment");
        statWorkerStatField = AccessTools.Field(typeof(StatWorker), "stat");
        GearAffectsStats = (Func<ThingDef, StatDef, bool>)AccessTools.Method(typeof(StatWorker), "GearAffectsStat")
            .CreateDelegate(typeof(Func<ThingDef, StatDef, bool>));
        InfoTextLineFromGear = (Func<Thing, StatDef, string>)AccessTools
            .Method(typeof(StatWorker), "InfoTextLineFromGear").CreateDelegate(typeof(Func<Thing, StatDef, string>));
        new Harmony("Mlie.TakisRandomStuff.Shields").PatchAll(Assembly.GetExecutingAssembly());
    }

    public static void StatWorkerInjection_AddShieldValue(ref float result, Pawn_EquipmentTracker equipment,
        StatDef stat)
    {
        var shield = equipment.GetShield();
        if (shield != null)
        {
            result += shield.def.equippedStatOffsets.GetStatOffsetFromList(stat);
        }
    }

    public static void StatWorkerInjection_BuildShieldString(StringBuilder stringBuilder,
        Pawn_EquipmentTracker equipment, StatDef stat)
    {
        var shield = equipment.GetShield();
        if (shield != null && GearAffectsStats(shield.def, stat))
        {
            stringBuilder.AppendLine(InfoTextLineFromGear(shield, stat));
        }
    }
}