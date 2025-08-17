using AthenaFramework;
using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;


namespace I_WithAthenaFramework
{
    [StaticConstructorOnStartup]
    public static class HarmonyPatches
    {
        static HarmonyPatches()
        {
            Harmony harmony = new Harmony("rimworld.LTS.implants.WithAthenaFramework");
            //Harmony.DEBUG = true;
            harmony.PatchAll();
        }
    }



    [HarmonyPatch(typeof(CompAbilityEffect_LaunchProjectileBurst))]
    [HarmonyPatch(nameof(CompAbilityEffect_LaunchProjectileBurst.PostExposeData))]
    class CompAbilityEffect_LaunchProjectileBurst_PostExposeData_patch //disables PostExposeData, which causes problems mid-firing. temporary solution to curTarget save issue
    {
        [HarmonyPrefix]
        public static bool CompAbilityEffect_LaunchProjectileBurst_PostExposeData_Prefix(CompAbilityEffect_LaunchProjectileBurst __instance)
        {
            return false;
        }
    }

    //[HarmonyPatch(typeof(CompAbilityEffect_LaunchProjectileBurst))]
    //[HarmonyPatch(nameof(CompAbilityEffect_LaunchProjectileBurst.PostExposeData))]
    //class CompAbilityEffect_LaunchProjectileBurst_PostExposeData_patch //replaces PostExposeData with a variant that has a null check on it's Scribe_Deep.Look
    //{
    //    [HarmonyPrefix]
    //    public static bool CompAbilityEffect_LaunchProjectileBurst_PostExposeData_Prefix(CompAbilityEffect_LaunchProjectileBurst __instance)
    //    {
    //        //if (!(__instance.curTarget is LocalTargetInfo target))
    //        //{
    //            __instance.curTarget = null;
    //        //}
    //        return true;
    //    }
    //}

    [HarmonyPatch(typeof(Pawn_EquipmentTracker))]
    [HarmonyPatch(nameof(Pawn_EquipmentTracker.DropAllEquipment))]
    class Pawn_EquipmentTracker_DropAllEquipment_patch //prevents dropping of weapon if pawn has deathgrip module
    {
        [HarmonyPrefix]
        public static bool Pawn_EquipmentTracker_DropAllEquipment_Prefix(ThingOwner<ThingWithComps> ___equipment, Pawn ___pawn)
        {
            if (___pawn.health.Downed && !___pawn.health.Dead)
            {
                if (___pawn.health.hediffSet.GetFirstHediffOfDef(HediffDef.Named("LTS_ModuleArm_DeathGrip")) != null && ___equipment.InnerListForReading.Any((ThingWithComps thing) => thing.def.IsWeapon))
                {
                    return false;
                }
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(AthenaFramework.HediffComp_Shield), "MaxEnergy", MethodType.Getter)]
    class HediffComp_Shield_MaxEnergy_Patch
    {
        [HarmonyPostfix]
        public static void MaxEnergyPostfix(ref float __result, AthenaFramework.HediffComp_Shield __instance)
        {
            if (__instance.parent.def.defName == "PsychokeneticShield")
            {
                __result *= __instance.Pawn?.GetStatValue(StatDefOf.PsychicSensitivity) ?? 0f;
            }
        }
    }
    //this really should've just been done with a new HediffComp that inherits from HediffComp_Shield and overrides MaxEnergy. Oh well.

    [HarmonyPatch(typeof(HediffComp_Modular))]
    [HarmonyPatch(nameof(HediffComp_Modular.RecacheGizmo))]
    class HediffComp_Modular_RecacheGizmo_patch //prevents ejection gizmo if implant has LTS_EyeModuleSlot, LTS_ArmModuleSlot or LTS_LegModuleSlot
    {
        [HarmonyPrefix]
        public static bool HediffComp_Modular_RecacheGizmo_Prefix(HediffComp_Modular __instance, Texture2D ___cachedEjectTex)
        {

            if (__instance.Pawn.Spawned)
            { //apparently this function is what's causing the athena crashes, because it's creating a new FloatMenuOption when it can't. hopefully this check should prevent that(?)

                List<FloatMenuOption> options = new List<FloatMenuOption>();
                __instance.ejectableModules = true;
                int validOptions = 0;
                for (int i = __instance.moduleHolder.Count - 1; i >= 0; i--)
                {
                    ThingWithComps module = __instance.moduleHolder[i];
                    CompUseEffect_HediffModule comp = module.TryGetComp<CompUseEffect_HediffModule>();
                    if (!comp.Ejectable || comp.Slots.Contains("LTS_EyeModuleSlot") || comp.Slots.Contains("LTS_ArmModuleSlot") || comp.Slots.Contains("LTS_LegModuleSlot"))//checks if eject gizmo should not be displayed. Find/make a better identifier later.
                    {
                        options.Add(new FloatMenuOption("Unable to eject " + module.LabelCap + " (" + comp.GetSlot.slotName + ")", null));
                    }
                    else
                    {
                        options.Add(new FloatMenuOption("Eject " + module.LabelCap + " (" + comp.GetSlot.slotName + ")", delegate
                        {
                            __instance.RemoveModule(module);
                        }));
                        validOptions++;
                    }
                }
                if (options.Count == 0 || validOptions == 0)
                {
                    options.Add(new FloatMenuOption("No ejectable modules", null));
                    __instance.ejectableModules = false;
                }
                __instance.ejectAction = new Command_Action();
                __instance.ejectAction.defaultLabel = "Eject module from " + __instance.parent.LabelCap + ((__instance.parent.Part != null) ? (" (" + __instance.parent.Part.LabelCap + ")") : "");
                __instance.ejectAction.defaultDesc = "Eject a module from " + __instance.parent.LabelCap + ((__instance.parent.Part != null) ? (" (" + __instance.parent.Part.LabelCap + ")") : "");
                __instance.ejectAction.icon = ___cachedEjectTex;
                //__instance.ejectAction.icon = ContentFinder<Texture2D>.Get("UI/Gizmos/EjectModule");
                __instance.ejectAction.action = delegate
                {
                    Find.WindowStack.Add(new FloatMenu(options));
                };

            }

            return false;
        }
    }
}
