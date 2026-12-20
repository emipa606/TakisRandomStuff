using RimWorld;
using UnityEngine;
using Verse;

namespace AR_PawnShields;

public class CompShield : ThingComp
{
    public CompProperties_Shield ShieldProps => props as CompProperties_Shield;

    public virtual bool IsBroken
    {
        get
        {
            if (!ShieldProps.canBeAutoDiscarded)
            {
                return false;
            }

            return parent.HitPoints / (float)parent.MaxHitPoints <= ShieldProps.healthAutoDiscardThreshold;
        }
    }

    public virtual SoundDef BlockSound
    {
        get
        {
            var list = parent.Stuff?.stuffProps?.categories;
            if (list.NullOrEmpty())
            {
                return ShieldProps?.defaultSound ?? SoundDefOf.MetalHitImportant;
            }

            var dictionary = ShieldProps?.stuffedSounds;
            if (dictionary == null)
            {
                return ShieldProps?.defaultSound ?? SoundDefOf.MetalHitImportant;
            }

            if (dictionary.TryGetValue(list?[0], out var value))
            {
                return value;
            }

            return ShieldProps?.defaultSound ?? SoundDefOf.MetalHitImportant;
        }
    }

    public virtual bool AbsorbDamage(Pawn defender, DamageInfo dinfo, bool ranged)
    {
        var flag = false;
        if (ShieldProps.canBlockMelee && !ranged)
        {
            if (Rand.Chance(defender.GetStatValue(ShieldStatsDefOf.TRS_MeleeShieldBlockChance)))
            {
                flag = true;
            }
        }
        else if (ShieldProps.canBlockRanged && ranged &&
                 Rand.Chance(defender.GetStatValue(ShieldStatsDefOf.TRS_RangedShieldBlockChance)))
        {
            flag = true;
        }

        if (!flag)
        {
            return false;
        }

        if (ShieldProps.useFatigue)
        {
            var sevOffset = dinfo.Amount * ShieldProps.damageToFatigueFactor;
            HealthUtility.AdjustSeverity(defender, ShieldHediffDefOf.TRS_ShieldFatigue, sevOffset);
        }

        if (ShieldProps.shieldTakeDamage)
        {
            var num = Mathf.CeilToInt(dinfo.Amount * parent.GetStatValue(ShieldStatsDefOf.TRS_Shield_DamageAbsorbed));
            var dinfo2 = new DamageInfo(dinfo);
            dinfo2.SetAmount(num);
            parent.TakeDamage(dinfo2);
        }

        if (parent.HitPoints <= 0)
        {
            return false;
        }

        MakeBlockEffect(defender, dinfo, ranged);
        return true;
    }

    public virtual void MakeBlockEffect(Pawn defender, DamageInfo dinfo, bool ranged)
    {
        FleckMaker.ThrowMicroSparks(defender.Position.ToVector3(), defender.Map);
    }

    public virtual void RenderShield(Thing thing, Pawn pawn)
    {
        if (!ShieldProps.renderProperties.renderWhenPeaceful && !PawnRenderUtility.CarryWeaponOpenly(pawn))
        {
            return;
        }

        var rotation = pawn.Rotation;
        var drawPos = pawn.Drawer.DrawPos;
        drawPos += ShieldProps.renderProperties.OffsetFromRotation(rotation);
        if (ShieldProps.wieldedGraphic != null && ShieldProps.wieldedGraphic.Graphic.MatSingle != null)
        {
            if (rotation == Rot4.North)
            {
                var num = 0f - thing.def.equippedAngleOffset;
                if (ShieldProps.renderProperties.flipRotation)
                {
                    num = 0f - num;
                }

                if (ShieldProps.useColoredVersion)
                {
                    ShieldProps.wieldedGraphic.GraphicColoredFor(thing).Draw(drawPos, rotation, thing, num);
                }
                else
                {
                    ShieldProps.wieldedGraphic.Graphic.Draw(drawPos, rotation, thing, num);
                }
            }
            else if (rotation == Rot4.South)
            {
                var num2 = thing.def.equippedAngleOffset;
                if (ShieldProps.renderProperties.flipRotation)
                {
                    num2 = 0f - num2;
                }

                if (ShieldProps.useColoredVersion)
                {
                    ShieldProps.wieldedGraphic.GraphicColoredFor(thing).Draw(drawPos, rotation, thing, num2);
                }
                else
                {
                    ShieldProps.wieldedGraphic.Graphic.Draw(drawPos, rotation, thing, num2);
                }
            }
            else if (ShieldProps.useColoredVersion)
            {
                ShieldProps.wieldedGraphic.GraphicColoredFor(thing).Draw(drawPos, rotation, thing);
            }
            else
            {
                ShieldProps.wieldedGraphic.Graphic.Draw(drawPos, rotation, thing);
            }
        }
        else
        {
            thing.Graphic.Draw(drawPos, rotation, thing);
        }
    }
}