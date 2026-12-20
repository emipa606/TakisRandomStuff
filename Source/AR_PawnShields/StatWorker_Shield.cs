using RimWorld;
using Verse;

namespace AR_PawnShields;

public class StatWorker_Shield : StatWorker
{
    public override void FinalizeValue(StatRequest req, ref float val, bool applyPostProcess)
    {
        if (IsDisabledForShield(req))
        {
            val = 0f;
        }
        else
        {
            base.FinalizeValue(req, ref val, applyPostProcess);
        }
    }

    public override string GetExplanationFinalizePart(StatRequest req, ToStringNumberSense numberSense, float finalVal)
    {
        var text = base.GetExplanationFinalizePart(req, numberSense, finalVal);
        if (IsDisabledForShield(req))
        {
            text = text + " (" + GetDisabledExplanation() + ")";
        }

        return text;
    }

    public override string GetExplanationUnfinalized(StatRequest req, ToStringNumberSense numberSense)
    {
        return !IsDisabledForShield(req) ? base.GetExplanationUnfinalized(req, numberSense) : "";
    }

    public override bool ShouldShowFor(StatRequest req)
    {
        if (req.Def is ThingDef thingDef)
        {
            return thingDef.HasComp(typeof(CompShield));
        }

        return false;
    }

    private bool IsDisabledForShield(StatRequest req)
    {
        if (req.Def is not ThingDef def)
        {
            return false;
        }

        var compShieldProperties = def.GetCompShieldProperties();
        return compShieldProperties != null && IsDisabledForShield(compShieldProperties);
    }

    protected virtual bool IsDisabledForShield(CompProperties_Shield shieldProps)
    {
        return false;
    }

    protected virtual string GetDisabledExplanation()
    {
        return "";
    }
}