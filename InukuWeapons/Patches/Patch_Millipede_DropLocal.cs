using HarmonyLib;
using GadgetCore.API;
using System.Reflection;
using UnityEngine;

namespace InukuWeapons.Patches
{
    [HarmonyPatch(typeof(Millipede))]
    [HarmonyPatch("DropLocal")]
    [HarmonyGadget("InukuWeapons")]
    public static class Patch_Millipede_DropLocal
    {
        static MethodInfo GetRandomTierInfo = AccessTools.DeclaredMethod(typeof(Millipede), "GetRandomTier");
        [HarmonyPrefix]
        public static void Prefix(Millipede __instance)
        {
            if(__instance.wormDisassemble?.transform.name.StartsWith("lavadragon") == true)
            {
                if(Random.Range(0f, 1f) <= 0.05f)
                {
                    __instance.GetComponent<AudioSource>().PlayOneShot((AudioClip)Resources.Load("Au/glitter"), Menuu.soundLevel / 10f);
                    GadgetCoreAPI.SpawnItemLocal(__instance.transform.position, new Item(InukuWeapons.fireSword.GetID(), 1, 0, (int)GetRandomTierInfo.Invoke(__instance, null), 0, new int[3], new int[3]));
                }
            }
        }
    }
}