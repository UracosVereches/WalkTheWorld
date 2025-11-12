using HarmonyLib;
using RimWorld.Planet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Verse.AI;
using Verse;
using RimWorld;
using Unity.Jobs;
using Verse.AI.Group;
using Verse.Noise;

namespace WalkTheWorld.HarmonyPatches
{
    // Make custom toil in Goto job to detect drafted pawns on the map edge for travel preparation
    // Custom toil is called when job is finished, i.e. when pawn arrived at its destination
    [HarmonyPatch(typeof(JobDriver_Goto), "MakeNewToils")]
    public static class JobDriver_Goto_MakeNewToils_Patch
    {
        static IEnumerable<Toil> Postfix(IEnumerable<Toil> __result, JobDriver_Goto __instance)
        {
            Job job = __instance.job;

            foreach (var r in __result)
            {
                yield return r;
            }

            Pawn pawn = __instance.pawn;

            Toil toil = ToilMaker.MakeToil("MakeNewToils");
            toil.initAction = delegate
            {
                if (!pawn.Drafted)
                    return;

                if (!(pawn.Map is Map map))
                    return;

                IntVec3 pawnPos = pawn.Position;
                WalkTheWorld WalkTheWorld = WalkTheWorld.Instance;

                if (!WalkTheWorld_WorldTileUtility.IsOnEdge(pawnPos, map) || pawnPos == WalkTheWorld.lastEnterPos)
                    return;

                if (Find.TickManager.TicksGame - WalkTheWorld.lastEnterTick < WalkTheWorld.TicksCooldown || !WorldRendererUtility.DrawingMap || Find.Selector.SelectedPawns.Count <= 0)
                    return;

                // You have to walk off the edge before you can try to re-enter the map
                // In my experience, this makes travel slightly more inconvenient with the newer toil system, but it works fine with the previous 64-tick check.
                //if (pawn.WasOnEdge())
                    //return;

                WalkTheWorld.lastEnterTick = Find.TickManager.TicksGame;
                PlanetTile targetTile = WalkTheWorld_WorldTileUtility.GetTileInDirection(map.Tile, WalkTheWorld_WorldTileUtility.ToDirection8Way(WalkTheWorld_WorldTileUtility.GetDirectionFromCenter(map, pawnPos)));
                WalkTheWorld.lastEnterPos = pawnPos;

                if (!WalkTheWorld_WorldTileUtility.isTileWalkable(targetTile) || targetTile == -1)
                    return;
                if (WalkTheWorldMod.Settings.showConfirmationPreviewMenu)
                {
                    WalkTheWorld.ShowConfirmationWindow(targetTile, pawn);
                }
                else
                {
                    var mapGenerator = new MapGenerator(targetTile);
                    mapGenerator.StartGeneration();
                    WalkTheWorld.FinalizeTravel(pawn, mapGenerator.generatedMap);
                }
            };
            toil.defaultCompleteMode = ToilCompleteMode.Instant;

            yield return toil;
        }
    }
}
