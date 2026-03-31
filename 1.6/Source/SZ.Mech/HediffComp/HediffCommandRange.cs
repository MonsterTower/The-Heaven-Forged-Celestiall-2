using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace SZ.Mech
{
    public class HediffCommandRange : HediffWithComps
    {
        public Pawn owner;


        /// <summary>
        /// 该hediff被添加
        /// </summary>
        public override void PostMake()
        {
            base.PostMake();
        }


        public override void PostTick()
        {
            base.PostTick();
            if(owner.Map != this.pawn.Map)
            {
                this.pawn.health.RemoveHediff(this);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref owner, "owner");
        }
    }
}
