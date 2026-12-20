using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;

namespace AR_PawnShields;

[HarmonyPatch(typeof(StatWorker), "GetValueUnfinalized")]
public static class StatWorker_GetValueUnfinalized
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase method,
        ILGenerator ilGen)
    {
        var list = instructions.AsList();
        var locals = new Locals(method);
        var num = list.FindSequenceIndex(Locals.IsLdloc,
            instruction => instruction.LoadsField(HarmonyPatches.pawnEquipmentField),
            instruction => !instruction.IsBrfalse());
        var targetLabel = (Label)list[num + 3].operand;
        var index = list.FindIndex(num + 3,
            instruction => locals.IsStloc(instruction, out var local) && local.LocalType == typeof(float));
        var num2 = list.FindIndex(num + 3, instruction => instruction.labels.Contains(targetLabel));
        var labelsToTransfer = from instruction in list.GetRange(num + 3, num2 - (num + 3))
            where instruction.operand is Label
            select (Label)instruction.operand;
        list.SafeInsertRange(num2, new List<CodeInstruction>([
            locals.FromStloc(list[index]).ToLdloca(),
            list[num].Clone(),
            list[num + 1].Clone(),
            new CodeInstruction(OpCodes.Ldarg_0),
            new CodeInstruction(OpCodes.Ldfld, HarmonyPatches.statWorkerStatField),
            new CodeInstruction(OpCodes.Call,
                AccessTools.Method(typeof(HarmonyPatches), "StatWorkerInjection_AddShieldValue"))
        ]), labelsToTransfer);
        return list;
    }
}