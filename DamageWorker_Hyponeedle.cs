using Verse;
using System.Linq;

namespace SockosNeedle_Weaponry;

public class DamageWorker_Hyponeedle : DamageWorker_Stab
{
    public override DamageResult Apply(DamageInfo dinfo, Thing thing)
    {
        DamageResult result = base.Apply(dinfo, thing);

       if (thing is Pawn pawn &&
            result.hediffs != null &&
            result.hediffs.Any(hediff => hediff.def.defName == "Stab"))
        {
            Hediff hediff = HediffMaker.MakeHediff(
                DefDatabase<HediffDef>.GetNamed("EmbeddedHyponeedles"),
                pawn
            );

        if (dinfo.Def.defName == "HyponeedleExplosion")
            {
                hediff.Severity = Rand.Range(0.1f, 0.5f);
            }
        else
            {
                hediff.Severity = 0.1f;
            }
            pawn.health.AddHediff(hediff);
        }

        return result;
    }
}