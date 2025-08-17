using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using Verse.AI;
using VFED;

namespace I_Deserters
{
    [StaticConstructorOnStartup]
    public static class HarmonyPatches
    {
        static HarmonyPatches()
        {
            Harmony harmony = new Harmony("rimworld.LTS.implants.Deserters");
            harmony.PatchAll();
        }
    }

    //[HarmonyPatch(typeof(VFED.HarmonyPatches.MiscPatches))]
    //[HarmonyPatch(nameof(VFED.HarmonyPatches.MiscPatches.CheckBiosecurity))]

    //[HarmonyPatch(typeof(VFED.HarmonyPatches.MiscPatches), nameof(VFED.HarmonyPatches.MiscPatches.CheckBiosecurity), typeof(bool))]
    //[HarmonyPatch(typeof(VFED.HarmonyPatches.MiscPatches))]
    //[HarmonyPatch(nameof(VFED.HarmonyPatches.MiscPatches.CheckBiosecurity))]
    //[HarmonyPatch(typeof(bool))]

    [HarmonyPatch(typeof(VFED.HarmonyPatches.MiscPatches), nameof(VFED.HarmonyPatches.MiscPatches.CheckBiosecurity), typeof(Thing), typeof(Pawn), typeof(List<FloatMenuOption>))]

    class VFED_HarmonyPatches_MiscPatches_CheckBiosecurity_Patch
    {
        [HarmonyPrefix]
        static bool CheckBiosecurityPrefix(Thing t, Pawn p, List<FloatMenuOption> opts, ref bool __result)
        {
            return false;
        }

        [HarmonyPostfix]
        public static void CheckBiosecurityPostfix(Thing t, Pawn p, List<FloatMenuOption> opts, ref bool __result)
        {
            if (t is Building_CrateBiosecured && !p.story.AllBackstories.Any((BackstoryDef backstory) => backstory.spawnCategories.Contains("ImperialRoyal")) && p.health?.hediffSet?.GetFirstHediffOfDef(HediffDef.Named("BiochameleonDevice")) == null)
            {
                opts.Add(new FloatMenuOption("CannotOpen".Translate(t) + ": " + "VFED.CantOpenBiosecured".Translate().CapitalizeFirst(), null));
                __result = true;
            }
            else
            {
                __result = false;
            }
        }
    }

    //[HarmonyPatch(typeof(VFED.HarmonyPatches.MiscPatches), "CheckBiosecurity", MethodType.Getter)]
    //class HediffComp_Shield_MaxEnergy_Patch
    //{
    //    [HarmonyPrefix]
    //    static bool CheckBiosecurityPrefix()
    //    {
    //        return false;
    //    }

    //    //[HarmonyPostfix]
    //    //public static void CheckBiosecurityPostfix(Pawn pawn, Thing t, ref bool __result)
    //    //{
    //    //    if (__result && t is Building_CrateBiosecured && !pawn.story.AllBackstories.Any((BackstoryDef backstory) => backstory.spawnCategories.Contains("ImperialRoyal")) && pawn.health?.hediffSet?.GetFirstHediffOfDef(HediffDef.Named("BiochameleonDevice")) == null)
    //    //    {
    //    //        __result = false;
    //    //        JobFailReason.Is("VFED.CantOpenBiosecured".Translate());
    //    //    }
    //    //}
    //}
}
