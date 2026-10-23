using HarmonyLib;
using GadgetCore.API;
using System.Reflection;
using UnityEngine;

namespace InukuWeapons.Patches
{
    [HarmonyPatch(typeof(EnemyScript))]
    [HarmonyPatch("DropLocal")]
    [HarmonyGadget("InukuWeapons")]
    public static class Patch_EnemyScript_DropLocal
    {
        static MethodInfo GetRandomTierInfo = AccessTools.DeclaredMethod(typeof(EnemyScript), "GetRandomTier");
        [HarmonyPrefix]
        public static void Prefix(EnemyScript __instance)
        {
            string name = __instance.transform.name;
            //InukuWeapons.Log("EnemyScript_DropLocal: " + name); // todo: comment out
            
            if(name.StartsWith("gruu"))
            {
                if(Random.Range(0f, 1f) <= 0.05f)
                {
                    __instance.GetComponent<AudioSource>().PlayOneShot((AudioClip)Resources.Load("Au/glitter"), Menuu.soundLevel / 10f);
                    GadgetCoreAPI.SpawnItemLocal(__instance.transform.position, new Item(InukuWeapons.gun.GetID(), 1, 0, (int)GetRandomTierInfo.Invoke(__instance, null), 0, new int[3], new int[3]));
                }
            }
            else if(name.StartsWith("beelzeblob"))
            {
                if(Random.Range(0f, 1f) <= 0.05f)
                {
                    __instance.GetComponent<AudioSource>().PlayOneShot((AudioClip)Resources.Load("Au/glitter"), Menuu.soundLevel / 10f);
                    GadgetCoreAPI.SpawnItemLocal(__instance.transform.position, new Item(InukuWeapons.cannon.GetID(), 1, 0, (int)GetRandomTierInfo.Invoke(__instance, null), 0, new int[3], new int[3]));
                }
            }
            else if(name.StartsWith("Shroomwizard"))
            {
                if(Random.Range(0f, 1f) <= 0.05f)
                {
                    __instance.GetComponent<AudioSource>().PlayOneShot((AudioClip)Resources.Load("Au/glitter"), Menuu.soundLevel / 10f);
                    GadgetCoreAPI.SpawnItemLocal(__instance.transform.position, new Item(InukuWeapons.staff.GetID(), 1, 0, (int)GetRandomTierInfo.Invoke(__instance, null), 0, new int[3], new int[3]));
                }
            }
            else if(name.StartsWith("golem"))
            {
                if(Random.Range(0f, 1f) <= 0.05f)
                {
                    __instance.GetComponent<AudioSource>().PlayOneShot((AudioClip)Resources.Load("Au/glitter"), Menuu.soundLevel / 10f);
                    GadgetCoreAPI.SpawnItemLocal(__instance.transform.position, new Item(InukuWeapons.armor.GetID(), 1, 0, (int)GetRandomTierInfo.Invoke(__instance, null), 0, new int[3], new int[3]));
                }
            }
        }
    }
}