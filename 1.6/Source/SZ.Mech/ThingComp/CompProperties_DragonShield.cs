using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using Verse.Sound;

namespace SZ.Mech
{
    public class CompProperties_DragonShield : CompProperties_ProjectileInterceptor
    {
        public CompProperties_DragonShield()
        {
            compClass = typeof(CompDragonShield);
        }
    }

    public class CompDragonShield : CompProjectileInterceptor
    {
        new public CompProperties_DragonShield Props => (CompProperties_DragonShield)props;

        public int effectTicker = 1;

        public static int maxTicker = 70;

        public static int multiplier = 3;

        public int stage = 0;

        private static readonly Color InactiveColor = new Color(0.2f, 0.2f, 0.2f);

        private static readonly MaterialPropertyBlock MatPropertyBlock = new MaterialPropertyBlock();

        private Material ForceFieldMat
        {
            get
            {
                int id = effectTicker / multiplier;
                return MaterialPool.MatFrom("Things/Mote/DragonLightning/DragonLightning_002_" + id.ToString().PadLeft(4, '0'), ShaderDatabase.MoteGlow);
            }
        }

        public override void CompTick()
        {
            base.CompTick();

            effectTicker++;
            if (effectTicker >= maxTicker * multiplier)
            {
                effectTicker = 1;
            }

            Pawn dragon = (Pawn)parent;
            if (dragon.IsHashIntervalTick(61))
            {
                if (dragon.Spawned && !dragon.DeadOrDowned && dragon.Map != null && dragon.Faction != null)
                {
                    List<Pawn> list = dragon.Map.mapPawns.AllPawnsSpawned.ToList().FindAll(p => (p.Faction == null || p.Faction.HostileTo(dragon.Faction)) && p.Position.DistanceTo(dragon.Position) <= Props.radius);
                    foreach (Pawn pawn in list)
                    {
                        if (pawn.stances.stunner.Stunned)
                        {
                            continue;
                        }
                        if (pawn.TakeDamage(new DamageInfo(DamageDefOf.EMP, 50, 0, -1, dragon)) != null)
                        {
                            if (pawn.stances.stunner.Stunned)
                            {
                                DoStrike(pawn.Position, pawn.Map);
                            }
                        }
                    }
                }
            }
        }

        public override void PostPostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            Pawn dragon = (Pawn)parent;
            if (dragon.Faction == Faction.OfPlayer)
            {
                return;
            }
            float percent = dragon.health.summaryHealth.SummaryHealthPercent;
            Ability ability1 = dragon.abilities.GetAbility(SZDefOf.DragonFly);
            Ability ability2 = dragon.abilities.GetAbility(SZDefOf.DragonFly2);
            if (percent < 0.7f && stage < 1)
            {
                stage++;
                if (ability1 != null)
                {
                    ability1.verb.TryStartCastOn(dragon);
                }
                else if (ability2 != null)
                {
                    ability2.verb.TryStartCastOn(dragon);
                }
            }
            else if (percent < 0.4f && stage < 2)
            {
                stage++;
                if (ability1 != null)
                {
                    ability1.verb.TryStartCastOn(dragon);
                }
                else if (ability2 != null)
                {
                    ability2.verb.TryStartCastOn(dragon);
                }
            }
            else if (percent < 0.1f && stage < 3)
            {
                stage++;
                if (ability1 != null)
                {
                    ability1.verb.TryStartCastOn(dragon);
                }
                else if (ability2 != null)
                {
                    ability2.verb.TryStartCastOn(dragon);
                }
            }
        }

        public override void PostDraw()
        {
            base.PostDraw();
            Pawn pawn = (Pawn)parent;
            if (pawn.Faction == Faction.OfPlayer && !pawn.Drafted)
            {
                return;
            }
            if (Active)
            {
                Vector3 drawPos = parent.DrawPos;
                drawPos.y = AltitudeLayer.MoteOverhead.AltitudeFor(1f);
                Color value = (!Active && Find.Selector.IsSelected(parent)) ? InactiveColor : Props.color;
                value.a = 0.75f;
                MatPropertyBlock.SetColor(ShaderPropertyIDs.Color, value);
                Matrix4x4 matrix = default(Matrix4x4);
                matrix.SetTRS(drawPos, Quaternion.identity, (new Vector3(Props.radius * 2f * 1.16015625f, 1f, Props.radius * 2f * 1.16015625f) * 1.15f).WithY(1f));
                Graphics.DrawMesh(MeshPool.plane10, matrix, ForceFieldMat, 0, null, 0, MatPropertyBlock);
            }
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref effectTicker, "effectTicker");
            Scribe_Values.Look(ref stage, "stage");
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo gizmo in base.CompGetGizmosExtra())
            {
                yield return gizmo;
            }
            if (DebugSettings.ShowDevGizmos)
            {
                Command_Action command_Action = new Command_Action();
                command_Action.defaultLabel = "DEV: Show Lord";
                command_Action.action = delegate
                {
                    Pawn dragon = (Pawn)parent;
                    if (dragon.TryGetLord(out Lord lord))
                    {
                        Log.Warning(lord.LordJob.GetType().ToString());
                    }
                };
                yield return command_Action;
            }
            yield break;
        }

        public void DoStrike(IntVec3 strikeLoc, Map map)
        {
            SoundDefOf.Thunder_OffMap.PlayOneShotOnCamera(map);
            if (!strikeLoc.IsValid)
            {
                strikeLoc = CellFinderLoose.RandomCellWith((IntVec3 sq) => sq.Standable(map) && !map.roofGrid.Roofed(sq), map);
            }

            if (!strikeLoc.Fogged(map))
            {
                Vector3 loc = strikeLoc.ToVector3Shifted();
                for (int i = 0; i < 4; i++)
                {
                    FleckMaker.ThrowSmoke(loc, map, 1.5f);
                    FleckMaker.ThrowMicroSparks(loc, map);
                    FleckMaker.ThrowLightningGlow(loc, map, 1.5f);
                }
            }

            SoundInfo info = SoundInfo.InMap(new TargetInfo(strikeLoc, map));
            SoundDefOf.Thunder_OnMap.PlayOneShot(info);
        }
    }
}
