using Verse;

namespace AR_PawnShields;

[StaticConstructorOnStartup]
public static class Shields
{
    static Shields()
    {
        PawnShieldGenerator.Reset();
    }
}