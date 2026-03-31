using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using Verse.AI;

namespace SZ.Mech
{
    public class AbilityDragonFly: Ability
    {
        public override bool AICanTargetNow(LocalTargetInfo target)
        {
            var boolA = base.AICanTargetNow(target);
            return boolA;
        }
        public override Job GetJob(LocalTargetInfo target, LocalTargetInfo destination)
        {
            var job = base.GetJob(target, destination);
            return job;
        }
    }
}
