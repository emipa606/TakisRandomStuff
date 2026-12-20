using System.Collections.Generic;
using Verse;

namespace AR_PawnShields;

public class ShieldPawnGeneratorProperties : DefModExtension
{
    public FloatRange shieldMoney = FloatRange.Zero;

    public List<string> shieldTags;

    public override IEnumerable<string> ConfigErrors()
    {
        if (shieldTags.NullOrEmpty())
        {
            yield return "shieldTags cannot be null or empty";
        }
    }
}