using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.BaseGen;
using UnityEngine;
using Verse;
using KCSG;

namespace SZ.Mech
{
    public class GenStep_CustomStructureGenMech : GenStep
    {
        public bool fullClear = false;
        public bool clearFogInRect = false;
        public bool preventBridgeable = false;

        public List<KCSG.StructureLayoutDef> structureLayoutDefs = new List<KCSG.StructureLayoutDef>();
        /// <summary>
        /// 这是一串字符分析索引，问题是索引名谁来定义的
        /// </summary>
        public List<TiledStructureDef> tiledStructures = new List<TiledStructureDef>();

        public List<string> symbolResolvers = new List<string>();

        public List<ThingDef> scatterThings = new List<ThingDef>();
        public List<ThingDef> filthTypes = new List<ThingDef>();
        public float scatterChance = 0.4f;

        public bool scaleWithQuest = false;

        public override int SeedPart => 916595355;

        public override void Generate(Map map, GenStepParams parms)
        {
            GenOption.customGenExt = new CustomGenOption
            {
                symbolResolvers = symbolResolvers,
                filthTypes = filthTypes,
                scatterThings = scatterThings,
                scatterChance = scatterChance,
            };

            // Tiled
            if (!tiledStructures.NullOrEmpty())
            {
                TileUtils.Generate(tiledStructures.RandomElement(), map.Center, map, scaleWithQuest ? CustomGenOption.GetRelatedQuest(map) : null);
                return;
            }
            // Normal
            KCSG.StructureLayoutDef layoutDef = structureLayoutDefs.RandomElement();



            var cellRect = CellRect.CenteredOn(map.Center, 50, 50);
            GenOption.GetAllMineableIn(cellRect, map);
            LayoutUtils.CleanRect(layoutDef, map, cellRect, fullClear);
            layoutDef.Generate(cellRect, map);

            if (GenOption.customGenExt.symbolResolvers?.Count > 0)
            {
                //Debug.Message("GenStep_CustomStructureGen - Additional symbol resolvers");
                BaseGen.symbolStack.Push("kcsg_runresolvers", new ResolveParams
                {
                    faction = Find.FactionManager.FirstFactionOfDef(SZDefOf.SZ_HeavenForgedCelestiall),
                    rect = cellRect
                }, null);
            }

            // Flood refog
            if (map.mapPawns.FreeColonistsSpawned.Count > 0)
            {
                FloodFillerFog.DebugRefogMap(map);
            }
            // Clear fog in rect if wanted
            if (clearFogInRect)
            {
                foreach (var c in cellRect)
                {
                    if (map.fogGrid.IsFogged(c))
                        map.fogGrid.Unfog(c);
                    else
                        MapGenerator.rootsToUnfog.Add(c);
                }
            }
        }
    }
}