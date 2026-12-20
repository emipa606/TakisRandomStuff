using System.Collections.Generic;
using RimWorld;
using Verse;

namespace AR_PawnShields;

public class StatPart_ShieldStatFactor : StatPart
{
    public StatDef shieldStat;

    public override void TransformValue(StatRequest req, ref float val)
    {
        var shield = GetShield(req);
        if (shield != null)
        {
            val *= shield.GetStatValue(shieldStat);
        }
        else
        {
            val = 0f;
        }
    }

    public override string ExplanationPart(StatRequest req)
    {
        var shield = GetShield(req);
        var text = string.Format(
            arg1: (shield?.GetStatValue(shieldStat) ?? 0f).ToStringByStyle(shieldStat.toStringStyle,
                ToStringNumberSense.Factor), format: "    {0}: {1}", arg0: shieldStat.LabelCap);
        if (shield == null)
        {
            text += $" ({"TRS_ShieldNotEquipped".Translate()})";
        }

        return text;
    }

    public override IEnumerable<Dialog_InfoCard.Hyperlink> GetInfoCardHyperlinks(StatRequest req)
    {
        var shield = GetShield(req);
        if (shield != null)
        {
            yield return new Dialog_InfoCard.Hyperlink(shield);
        }
    }

    private static ThingWithComps GetShield(StatRequest req)
    {
        if (req.Thing is Pawn pawn)
        {
            return pawn.GetShield();
        }

        return null;
    }
}