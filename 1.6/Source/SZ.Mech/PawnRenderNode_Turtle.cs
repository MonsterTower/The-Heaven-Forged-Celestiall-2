using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using UnityEngine;

namespace SZ.Mech
{
	public class PawnRenderNode_Turtle : PawnRenderNode
	{
		public PawnRenderNode_Turtle(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
			: base(pawn, props, tree)
		{
		}

		public override GraphicMeshSet MeshSetFor(Pawn pawn)
		{
			Graphic graphic = GraphicFor(pawn);
			if (graphic != null)
			{
				return MeshPool.GetMeshSetForSize(graphic.drawSize.x, graphic.drawSize.y);
			}
			return null;
		}

		public override Graphic GraphicFor(Pawn pawn)
		{
			PawnKindLifeStage curKindLifeStage = pawn.kindDef.lifeStages[0];
			PawnKindLifeStage curKindLifeStage_huddle = pawn.kindDef.lifeStages[1];
			bool flag = pawn.health.hediffSet.GetFirstHediffOfDef(SZDefOf.SZ_TurtleHuddle) != null;
			Graphic graphic;
			Color color = new Color(1, 1, 1);
			if (flag)
			{
				graphic = curKindLifeStage_huddle.bodyGraphicData.Graphic;
			}
			else
			{
				graphic = curKindLifeStage.bodyGraphicData.Graphic;
			}
			if ((pawn.Dead || (pawn.IsMutant && pawn.mutant.Def.useCorpseGraphics)) && curKindLifeStage.corpseGraphicData != null)
			{
				graphic = ((pawn.gender == Gender.Female && curKindLifeStage.femaleCorpseGraphicData != null) ? curKindLifeStage.femaleCorpseGraphicData.Graphic.GetColoredVersion(curKindLifeStage.femaleCorpseGraphicData.Graphic.Shader, graphic.Color, graphic.ColorTwo) : curKindLifeStage.corpseGraphicData.Graphic.GetColoredVersion(curKindLifeStage.corpseGraphicData.Graphic.Shader, graphic.Color, graphic.ColorTwo));
			}
			graphic.color = color;
			graphic.colorTwo = color;
			return graphic;
		}
	}
}
