using UnityEngine;
using Verse;
using Verse.AI;
using RimWorld;

namespace SZ.Mech
{
	public class JobGiver_Wait : ThinkNode_JobGiver
	{
		protected override Job TryGiveJob(Pawn pawn)
		{
			Job job = JobMaker.MakeJob(JobDefOf.Wait);
			return job;
		}
	}
}