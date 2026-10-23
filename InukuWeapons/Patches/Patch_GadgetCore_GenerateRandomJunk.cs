using GadgetCore.API;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace InukuWeapons.Patches
{
    [HarmonyPatch()]
    [HarmonyGadget("InukuWeapons")]
    public static class Patch_GadgetCore_GenerateRandomJunk
    {
        public static MethodInfo TargetMethod()
        {
            return typeof(GadgetCoreAPI).Assembly.GetType("GadgetCore.Patches.Patch_GameScript_GetSlotCrafted").GetMethod("GenerateRandomJunk", BindingFlags.NonPublic | BindingFlags.Static);
        }

        [HarmonyPostfix]
        public static void Postfix(GameScript instance, ref Item __result)
        {
            if(UnityEngine.Random.Range(0f, 1f) < 0.01f) // 1% chance to craft dagger *if* no other creation machine gear was crafted (85% of the time), so total chance should be 0.85%
                __result = new Item(InukuWeapons.dagger.GetID(), 1, 0, instance.GetRandomTier(), 0, new int[3], new int[3]);
        }
    }
}
