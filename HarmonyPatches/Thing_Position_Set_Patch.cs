using HarmonyLib;
using RimWorld.Planet;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace WalkTheWorld.HarmonyPatches
{
    [HarmonyPatch(typeof(Thing))]
    [HarmonyPatch("Position", MethodType.Setter)]
    public static class Thing_Position_Set_Patch
    {
        // Control WasOnEdge state
        // This system allows us to check if the pawn's previous position was at the map's edge.
        static void Prefix(Thing __instance, IntVec3 value)
        {
            try
            {
                if (!(__instance is Pawn pawn))
                    return;

                if (!(pawn.Map is Map map))
                    return;

                IntVec3 pawnOldPos = pawn.Position;

                if (!pawn.Drafted)
                    return;

                pawn.SetPawnWasOnEdge(WalkTheWorld_WorldTileUtility.IsOnEdge(pawnOldPos, map));
            }
            catch (Exception ex)
            {
                Log.Error($"Exception in Thing Position Set Prefix: {ex}");
            }

        }
    }
}
