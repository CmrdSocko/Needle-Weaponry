using Verse;

namespace SockosNeedle_Weaponry;

public class DamageWorker_Hyponeedle : DamageWorker_AddInjury
{
    public override DamageResult Apply(DamageInfo dinfo, Thing thing)
    {
        DamageResult result = base.Apply(dinfo, thing);

        if (thing is Pawn pawn && result.wounded)
        {
            Hediff hediff = HediffMaker.MakeHediff(
                DefDatabase<HediffDef>.GetNamed("EmbeddedHyponeedles"),
                pawn
            );

            hediff.Severity = 0.1f;
            pawn.health.AddHediff(hediff);
        }

        return result;
    }
}