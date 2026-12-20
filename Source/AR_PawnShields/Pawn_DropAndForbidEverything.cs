using HarmonyLib;
using Verse;

namespace AR_PawnShields;

[HarmonyPatch(typeof(Pawn), "DropAndForbidEverything")]
public static class Pawn_DropAndForbidEverything
{
    public static void Postfix(Pawn __instance)
    {
        if (!__instance.InContainerEnclosed)
        {
            return;
        }

        var shield = __instance.GetShield();
        if (shield != null)
        {
            __instance.equipment.TryTransferEquipmentToContainer(shield, __instance.holdingOwner);
        }
    }
}