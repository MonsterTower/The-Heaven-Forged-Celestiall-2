using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using UnityEngine;

namespace SZ.Mech
{
	public class Verb_BreachHarmer : Verb_MeleeAttack
	{
		private const float MeleeDamageRandomFactorMin = 0.8f;

		private const float MeleeDamageRandomFactorMax = 1.2f;

		private IEnumerable<DamageInfo> DamageInfosToApply(LocalTargetInfo target)
		{
			float num = verbProps.AdjustedMeleeDamageAmount(this, CasterPawn);
			float armorPenetration = verbProps.AdjustedArmorPenetration(this, CasterPawn);
			DamageDef def = verbProps.meleeDamageDef;
			BodyPartGroupDef bodyPartGroupDef = null;
			HediffDef hediffDef = null;
			QualityCategory qc = QualityCategory.Normal;
			num = Rand.Range(num * 0.8f, num * 1.2f);
			if (CasterIsPawn)
			{
				bodyPartGroupDef = verbProps.AdjustedLinkedBodyPartsGroup(tool);
				if (num >= 1f)
				{
					if (base.HediffCompSource != null)
					{
						hediffDef = base.HediffCompSource.Def;
					}
				}
				else
				{
					num = 1f;
					def = DamageDefOf.Blunt;
				}
			}
			ThingDef source;
			if (base.EquipmentSource != null)
			{
				source = base.EquipmentSource.def;
				base.EquipmentSource.TryGetQuality(out qc);
			}
			else
			{
				source = CasterPawn.def;
			}
			Vector3 direction = (target.Thing.Position - CasterPawn.Position).ToVector3();
			bool instigatorGuilty = !(caster is Pawn pawn) || !pawn.Drafted;
			DamageInfo damageInfo = new DamageInfo(def, num, armorPenetration, -1f, caster, null, source, DamageInfo.SourceCategory.ThingOrUnknown, null, instigatorGuilty);
			damageInfo.SetBodyRegion(BodyPartHeight.Undefined, BodyPartDepth.Outside);
			damageInfo.SetWeaponBodyPartGroup(bodyPartGroupDef);
			damageInfo.SetWeaponHediff(hediffDef);
			damageInfo.SetAngle(direction);
			damageInfo.SetTool(tool);
			damageInfo.SetWeaponQuality(qc);
			yield return damageInfo;
			if (tool != null && tool.extraMeleeDamages != null)
			{
				foreach (ExtraDamage extraMeleeDamage in tool.extraMeleeDamages)
				{
					if (Rand.Chance(extraMeleeDamage.chance))
					{
						num = extraMeleeDamage.amount;
						num = Rand.Range(num * 0.8f, num * 1.2f);
						damageInfo = new DamageInfo(extraMeleeDamage.def, num, extraMeleeDamage.AdjustedArmorPenetration(this, CasterPawn), -1f, caster, null, source);
						damageInfo.SetBodyRegion(BodyPartHeight.Undefined, BodyPartDepth.Outside);
						damageInfo.SetWeaponBodyPartGroup(bodyPartGroupDef);
						damageInfo.SetWeaponHediff(hediffDef);
						damageInfo.SetAngle(direction);
						yield return damageInfo;
					}
				}
			}
			if (!surpriseAttack || ((verbProps.surpriseAttack == null || verbProps.surpriseAttack.extraMeleeDamages.NullOrEmpty()) && (tool == null || tool.surpriseAttack == null || tool.surpriseAttack.extraMeleeDamages.NullOrEmpty())))
			{
				yield break;
			}
			IEnumerable<ExtraDamage> enumerable = Enumerable.Empty<ExtraDamage>();
			if (verbProps.surpriseAttack != null && verbProps.surpriseAttack.extraMeleeDamages != null)
			{
				enumerable = enumerable.Concat(verbProps.surpriseAttack.extraMeleeDamages);
			}
			if (tool != null && tool.surpriseAttack != null && !tool.surpriseAttack.extraMeleeDamages.NullOrEmpty())
			{
				enumerable = enumerable.Concat(tool.surpriseAttack.extraMeleeDamages);
			}
			foreach (ExtraDamage item in enumerable)
			{
				int num2 = GenMath.RoundRandom(item.AdjustedDamageAmount(this, CasterPawn));
				float armorPenetration2 = item.AdjustedArmorPenetration(this, CasterPawn);
				DamageInfo damageInfo2 = new DamageInfo(item.def, num2, armorPenetration2, -1f, caster, null, source);
				damageInfo2.SetBodyRegion(BodyPartHeight.Undefined, BodyPartDepth.Outside);
				damageInfo2.SetWeaponBodyPartGroup(bodyPartGroupDef);
				damageInfo2.SetWeaponHediff(hediffDef);
				damageInfo2.SetAngle(direction);
				yield return damageInfo2;
			}
		}

		protected override DamageWorker.DamageResult ApplyMeleeDamageToTarget(LocalTargetInfo target)
		{
			DamageWorker.DamageResult result = new DamageWorker.DamageResult();
			if (!target.ThingDestroyed)
			{
				IntVec3 vec = target.Cell;
				if (CasterPawn != null && CasterPawn.IsCelestial(out bool imitation))
				{
					if (vec.IsValid)
                    {
						DamageDef def = imitation ? SZDefOf.SZ_BombSub : SZDefOf.SZ_Bomb;
						GenExplosion.DoExplosion(vec, target.Thing.Map, 2.9f, def, caster, 15, ignoredThings: new List<Thing>() { caster });
					}

					Pawn pawn = CasterPawn;
					Hediff hediff = pawn.health.hediffSet.GetFirstHediffOfDef(SZDefOf.SZ_YongJiangHitAct, false);
					if (hediff == null)
					{
						hediff = pawn.health.AddHediff(SZDefOf.SZ_YongJiangHitAct, pawn.health.hediffSet.GetBrain(), null, null);
						hediff.Severity = 0.1f;
					}
					else
					{
						hediff.Severity += 0.5f;
					}
					HediffComp_Disappears hediffComp_Disappears = hediff.TryGetComp<HediffComp_Disappears>();
					if (hediffComp_Disappears != null)
					{
						hediffComp_Disappears.ticksToDisappear = 300;
					}
				}
			}
			foreach (DamageInfo item in DamageInfosToApply(target))
			{
				if (target.ThingDestroyed)
				{
					break;
				}
				result = target.Thing.TakeDamage(item);
			}
			return result;
		}
	}

}
