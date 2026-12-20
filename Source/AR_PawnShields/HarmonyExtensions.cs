using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;

namespace AR_PawnShields;

public static class HarmonyExtensions
{
    public static void SafeInsertRange(this List<CodeInstruction> instructions, int insertionIndex,
        IEnumerable<CodeInstruction> newInstructions, IEnumerable<Label> labelsToTransfer = null,
        IEnumerable<ExceptionBlock> blocksToTransfer = null)
    {
        var otherInstruction = instructions[insertionIndex];
        instructions.InsertRange(insertionIndex, newInstructions);
        instructions[insertionIndex].TransferLabelsAndBlocksFrom(otherInstruction, labelsToTransfer, blocksToTransfer);
    }

    extension(CodeInstruction instruction)
    {
        private void TransferLabelsAndBlocksFrom(CodeInstruction otherInstruction,
            IEnumerable<Label> labelsToTransfer = null, IEnumerable<ExceptionBlock> blocksToTransfer = null)
        {
            var labels = instruction.labels;
            IEnumerable<Label> collection;
            if (labelsToTransfer != null)
            {
                collection = labelsToTransfer.Where(otherInstruction.labels.Remove);
            }
            else
            {
                IEnumerable<Label> enumerable = otherInstruction.labels.PopAll();
                collection = enumerable;
            }

            labels.AddRange(collection);
            var blocks = instruction.blocks;
            IEnumerable<ExceptionBlock> collection2;
            if (blocksToTransfer != null)
            {
                collection2 = blocksToTransfer.Where(otherInstruction.blocks.Remove);
            }
            else
            {
                IEnumerable<ExceptionBlock> enumerable2 = otherInstruction.blocks.PopAll();
                collection2 = enumerable2;
            }

            blocks.AddRange(collection2);
        }

        public bool IsBrfalse()
        {
            if (!(instruction.opcode == OpCodes.Brfalse_S))
            {
                return instruction.opcode == OpCodes.Brfalse;
            }

            return true;
        }
    }
}