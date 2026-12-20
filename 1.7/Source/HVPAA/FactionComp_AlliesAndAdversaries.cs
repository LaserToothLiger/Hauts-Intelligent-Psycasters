using HautsFramework;
using Verse;

namespace HVPAA
{
    /*in situations where there's tons of psycasters, HIPAA-AI will obviously incur a bigger performance cost.
     * To partially meliorate this, psycasters of a given faction intermittently share their determinations of who their allies and adversaries are.
     * This is handled by each faction's AlliesAndAdversaries comp, which contains a mapsCovered dictionary (Map keys, MapALliesAndAdversaries values).
     * If a psycaster of that faction begins its casting attempt and realizes its current map isn't on the mapsCovered, it adds the map to the dictionary,
     *   along with a MapAlliesAndAdversaries object containing the allies, foes, and conditional flavors of ally it has determined.
     * This dictionary resets every 250 ticks to force periodic redeterminations.*/
    public class HautsFactionCompProperties_AlliesAndAdversaries : HautsFactionCompProperties
    {
        public HautsFactionCompProperties_AlliesAndAdversaries()
        {
            this.compClass = typeof(HautsFactionComp_AlliesAndAdversaries);
        }
    }
    public class HautsFactionComp_AlliesAndAdversaries : HautsFactionComp
    {
        public HautsFactionCompProperties_AlliesAndAdversaries Props
        {
            get
            {
                return (HautsFactionCompProperties_AlliesAndAdversaries)this.props;
            }
        }
        public override void CompPostTick()
        {
            base.CompPostTick();
            if (Find.TickManager.TicksGame % 250 == 0)
            {
                this.mapsCovered.Clear();
            }
        }
        public Dictionary<Map, MapAlliesAndAdversaries> mapsCovered = new Dictionary<Map, MapAlliesAndAdversaries>();
    }
    public class MapAlliesAndAdversaries
    {
        public MapAlliesAndAdversaries()
        {
            this.allies = new HashSet<Pawn>();
            this.alliesIfNice = new HashSet<Pawn>();
            this.alliesIfAnimalFriend = new HashSet<Pawn>();
            this.foes = new HashSet<Pawn>();
        }
        public HashSet<Pawn> allies = new HashSet<Pawn>();
        public HashSet<Pawn> alliesIfNice = new HashSet<Pawn>();
        public HashSet<Pawn> alliesIfAnimalFriend = new HashSet<Pawn>();
        public HashSet<Pawn> foes = new HashSet<Pawn>();
    }
}
