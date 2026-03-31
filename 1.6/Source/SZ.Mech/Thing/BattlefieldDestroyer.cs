using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.Sound;
using Verse.AI.Group;
using UnityEngine;

namespace SZ.Mech
{
    public class BattlefieldDestroyer : Pawn
    {
		public static float attackDuration = 20;

		public static float attackAngle = 15;

		public static SimpleCurve curve = new SimpleCurve
		{
			new CurvePoint(0f, attackAngle),
			new CurvePoint(1f, 0f),
		};

		public int ticker;

        public float angleZero;

        public float angle;

        public int restCount = 0;

        public Thing target;

        protected override void Tick()
        {
            base.Tick();

            if (ticker > 0)
            {
                Pawn pawn = target as Pawn;
                if (target == null || (pawn != null && pawn.Dead))
                {
                    Reset();
                    return;
                }

                if (equipment.Primary != null)
                {
                    equipment.Remove(equipment.Primary);
                }
                ticker--;
                CircleTick();
                return;
            }
            if (restCount > 0 && ticker == 0)
            {
                Pawn pawn = target as Pawn;
                if (target == null || (pawn != null && pawn.Dead))
                {
                    Reset();
                    return;
                }
                ticker = (int)attackDuration;
                angleZero = CelestialUtility.CalculateAngle(this, target);
                angle = angleZero - 60;
                restCount--;
                if (restCount == 1)
                {
                    angle += 120;
                }

                if (target != null)
                {
                    if (Spawned)
                    {
                        Drawer.Notify_MeleeAttackOn(target);
                    }

                    if (!Dead && Spawned)
                    {
                        stances.stagger.StaggerFor(95);
                    }

                    if (Spawned)
                    {
                        rotationTracker.FaceCell(target.Position);
                    }

                    if (caller != null)
                    {
                        caller.Notify_DidMeleeAttack();
                    }
                }

                if (!Spawned || Map == null)
                {
                    Reset();
                    return;
                }
                List<Thing> list = this.Map.listerThings.AllThings.FindAll(t => (t is Pawn || t is Building) && (t.Faction == null || t.Faction.HostileTo(this.Faction)) && (t.Position.DistanceTo(target.Position) <= 2.4f || t.Position.DistanceTo(this.Position) <= 1.9f));
                PoJunDamageExt ext = this.def.GetModExtension<PoJunDamageExt>();
                foreach (Thing victim in list)
                {
                    if (victim is Pawn p)
                    {
                        this.DamageVictim(p, DamageDefOf.Cut, ext.damage, ext.penetration);
                        if (p.RaceProps.IsFlesh)
                        {
                            EffecterDefOf.DamageDiminished_General.Spawn().Trigger(p, p);
                        }
                        else
                        {
                            EffecterDefOf.DamageDiminished_Metal.Spawn().Trigger(p, p);
                        }
                        CelestialUtility.DrawCleaving(p, this);
                    }
                    else if (victim is Building b && b.def.useHitPoints)
                    {
                        b.TakeDamage(new DamageInfo(DamageDefOf.Cut, ext.damage * 5, ext.penetration, -1f, pawn));
                        EffecterDefOf.DamageDiminished_Metal.Spawn().Trigger(b, b);
                    }
                    Recovered(ext.damage / 3, this);
                    SZDefOf.MeleeHit_ZeusHammer.PlayOneShot(victim);
                }
            }
        }

        public void CircleTick()
        {
            float value = curve.Evaluate(1 - ticker / attackDuration);
            if (restCount == 1)
            {
                angle -= value;
            }
            else
            {
                angle += value;
            }
            float distance = 1.6f;
            IsCelestial ext = this.def.GetModExtension<IsCelestial>();
            FleckDef def = ext.isImitation ? SZDefOf.Fleck_ImitationHalberd_Fast : SZDefOf.Fleck_Halberd_Fast;
            MakeFleck(def, -angle, DrawPos + new Vector3(distance * Mathf.Cos(angle * Mathf.Deg2Rad), 0, distance * Mathf.Sin(angle * Mathf.Deg2Rad)), Map, 1 / 30);

            if (!stances.FullBodyBusy)
            {
                this.stances.SetStance(new Stance_Cooldown((int)attackDuration * 3, null, null));
            }
            if (restCount == 0 && ticker == 0)
            {
                MechRepairUtility.GenerateWeapon(this);
            }
        }

        public void Reset()
        {
            ticker = 0;
            angle = 0;
            restCount = 0;
            target = null;
            if (equipment.Primary == null)
            {
                MechRepairUtility.GenerateWeapon(this);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
			Scribe_Values.Look(ref ticker, "ticker");
            Scribe_Values.Look(ref angleZero, "angleZero");
            Scribe_Values.Look(ref angle, "angle");
            Scribe_Values.Look(ref restCount, "restCount");
            Scribe_References.Look(ref target, "target");
        }

        public void MakeFleck(FleckDef fleckDef, float rotation, Vector3 loc, Map map, float solidTimeOverride = 1 / 90f)
        {
            if (loc.ShouldSpawnMotesAt(map))
            {
                FleckCreationData dataStatic = FleckMaker.GetDataStatic(loc, map, fleckDef, 1f);
                dataStatic.solidTimeOverride = solidTimeOverride;
                dataStatic.rotation = rotation;
                dataStatic.velocityAngle = Rand.Range(0, 360);
                dataStatic.velocitySpeed = 0.12f;
                map.flecks.CreateFleck(dataStatic);
            }
        }

        public void Recovered(float damageRecoved, Pawn pawn)
        {
            foreach (Hediff hediff in pawn.health.hediffSet.hediffs)
            {
                Hediff_Injury injury = hediff as Hediff_Injury;
                if (injury == null)
                {
                    continue;
                }
                else
                {
                    injury.Heal(damageRecoved);//每次恢复一个获得部位的血量
                    return;
                }
            }
        }
    }
}
