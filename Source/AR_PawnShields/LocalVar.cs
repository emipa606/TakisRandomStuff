using System;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace AR_PawnShields;

public readonly struct LocalVar : IEquatable<LocalVar>
{
    private readonly LocalVariableInfo local;

    public bool IsPinned => local.IsPinned;

    private int LocalIndex => local.LocalIndex;

    public Type LocalType => local.LocalType;

    internal LocalVar(LocalVariableInfo local)
    {
        this.local = local;
    }

    public CodeInstruction ToLdloca()
    {
        if (local is LocalBuilder operand)
        {
            return new CodeInstruction(OpCodes.Ldloca, operand);
        }

        var localIndex = LocalIndex;
        return localIndex > 255
            ? new CodeInstruction(OpCodes.Ldloca, (short)localIndex)
            : new CodeInstruction(OpCodes.Ldloca_S, (byte)localIndex);
    }

    public override bool Equals(object obj)
    {
        if (obj is LocalVar localVar)
        {
            return LocalIndex == localVar.LocalIndex;
        }

        return false;
    }

    public bool Equals(LocalVar other)
    {
        return LocalIndex == other.LocalIndex;
    }

    public static bool operator ==(LocalVar lhs, LocalVar rhs)
    {
        return lhs.LocalIndex == rhs.LocalIndex;
    }

    public static bool operator !=(LocalVar lhs, LocalVar rhs)
    {
        return lhs.LocalIndex != rhs.LocalIndex;
    }

    public override int GetHashCode()
    {
        return LocalIndex;
    }

    public override string ToString()
    {
        return local.ToString();
    }
}