using GadgetCore.API;
using HarmonyLib;
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using InukuWeapons.Scripts;

namespace InukuWeapons
{
    [Gadget("InukuWeapons", RequiredOnClients: false)]
    public class InukuWeapons : Gadget
    {
        public const string MOD_VERSION = "1.0"; // Set this to the version of your mod.
        public const string CONFIG_VERSION = "1.0"; // Increment this whenever you change your mod's config file.

        public static GadgetCore.GadgetLogger logger;

        public static FieldInfo attackingField = AccessTools.DeclaredField(typeof(PlayerScript), "attacking");
        public static FieldInfo canAttackField = AccessTools.DeclaredField(typeof(PlayerScript), "canAttack");
        public static FieldInfo tripleField = AccessTools.DeclaredField(typeof(PlayerScript), "triple");
        public static FieldInfo networkPlayerNField = AccessTools.DeclaredField(typeof(PlayerScript), "networkPlayerN");
        public static FieldInfo animField = AccessTools.DeclaredField(typeof(NetworkPlayerN), "anim");
        //MethodInfo TripleShotMethod = AccessTools.DeclaredMethod(typeof(PlayerScript), "TripleShot");

        public static ItemInfo fireSword;
        public static ItemInfo dagger;
        public static ItemInfo gun;
        public static ItemInfo cannon;
        public static ItemInfo staff;
        public static ItemInfo armor;

        public static Material cannonProjMat;
        public static Material cannonProjParticleMat;
        
        public static Material gunProjMat;
        public static Material gunProjParticleMat;

        static event Action<object[]> Net_Gun_OnAttackRPC;
        static event Action<object[]> Net_Cannon_OnAttackRPC;

        public static void Log(string text)
        {
            logger.Log(text);
        }


        protected override void LoadConfig()
        {
            logger = base.Logger;
        }


        protected override void Initialize()
        {
            InukuWeapons.Log("Initializing...");

            Texture2D fireSwordUseTex = GadgetCoreAPI.LoadTexture2D("FireSwordUse.png");
            Texture2D fireSwordInvTex = GadgetCoreAPI.LoadTexture2D("FireSwordInv.png");
            fireSword = new ItemInfo(ItemType.WEAPON, "Lava Blade", "Scales with STR + FTH/2", fireSwordInvTex, 20, new EquipStats(3, 2, 0, 0, 0, 2), HeldTex: fireSwordUseTex);
            fireSword.SetWeaponInfo(new float[6] { 0, 1, 0, 0, 0, 0.5f }, (AudioClip)Resources.Load("au/i/i300"));
            fireSword.Register("Lava Blade");
            fireSword.OnAttack += Weapons.FireSword.OnAttack;

            Texture2D daggerUseTex = GadgetCoreAPI.LoadTexture2D("DaggerUse.png");
            Texture2D daggerInvTex = GadgetCoreAPI.LoadTexture2D("DaggerInv.png");
            dagger = new ItemInfo(ItemType.WEAPON, "Morgul Dagger", "+15% Crit Chance\nScales with 2x STR", daggerInvTex, 20, new EquipStats(2, 3, 2, 0, 0, 0), HeldTex: daggerUseTex);
            dagger.SetWeaponInfo(new float[6] { 0, 2, 0, 0, 0, 0 }, (AudioClip)Resources.Load("au/i/i300"), 15);
            dagger.Register("Morgul Dagger");
            dagger.OnAttack += Weapons.Dagger.OnAttack;

            Texture2D gunUseTex = GadgetCoreAPI.LoadTexture2D("GunUse.png");
            Texture2D gunInvTex = GadgetCoreAPI.LoadTexture2D("GunInv.png");
            gun = new ItemInfo(ItemType.WEAPON, "Hollow Hunter", string.Empty, gunInvTex, 20, new EquipStats(0, 0, 2, 0, 3, 1), HeldTex: gunUseTex);
            gun.SetWeaponInfo(new float[6] { 0, 0, 1, 0, 0, 0 }, (AudioClip)Resources.Load("au/i/i400"));
            gun.Register("Gruu Gun");
            gun.OnAttack += Weapons.Gun.OnAttack;
            GadgetCoreAPI.RegisterCustomRPC("Net_Gun_OnAttack", (args) => Net_Gun_OnAttackRPC?.Invoke(args));
            Net_Gun_OnAttackRPC += Weapons.Gun.Net_InstantiateProjectile;
            //Log("Gun ID: " + gun.GetID());

            GameObject shot550 = (GameObject)Resources.Load("proj/shot550");
            gunProjMat = new Material(shot550.GetComponentInChildren<MeshRenderer>().material);
            gunProjMat.mainTexture = GadgetCoreAPI.LoadTexture2D("GunBullet.png");
            gunProjParticleMat = new Material(shot550.GetComponentInChildren<ParticleSystemRenderer>().material);
            gunProjParticleMat.mainTexture = gunProjMat.mainTexture;

            Texture2D cannonUseTex = GadgetCoreAPI.LoadTexture2D("CannonUse.png");
            Texture2D cannonInvTex = GadgetCoreAPI.LoadTexture2D("CannonInv.png");
            cannon = new ItemInfo(ItemType.WEAPON, "Beelzeblaster", string.Empty, cannonInvTex, 20, new EquipStats(2, 0, 3, 0, 0, 0), HeldTex: cannonUseTex);
            cannon.SetWeaponInfo(new float[6] { 0, 0, 1, 0, 0, 0 }, (AudioClip)Resources.Load("au/i/i450"));
            cannon.Register("Beelzeblaster");
            cannon.OnAttack += Weapons.Cannon.OnAttack;
            GadgetCoreAPI.RegisterCustomRPC("Net_Cannon_OnAttack", (args) => Net_Cannon_OnAttackRPC?.Invoke(args));
            Net_Cannon_OnAttackRPC += Weapons.Cannon.Net_InstantiateProjectile;

            GameObject wyvProj = (GameObject)Resources.Load("proj/wyvern");
            wyvProj.GetComponent<HazardScript>().damage = 10;
            GadgetCoreAPI.AddCustomResource("proj/wyvernCustom", wyvProj);
            cannonProjMat = new Material(wyvProj.GetComponentInChildren<MeshRenderer>().material);
            cannonProjMat.mainTexture = GadgetCoreAPI.LoadTexture2D("CannonBullet.png");
            cannonProjParticleMat = new Material(wyvProj.GetComponentInChildren<ParticleSystemRenderer>().material);
            cannonProjParticleMat.mainTexture = cannonProjMat.mainTexture;

            // New content below:
            GameObject staffProj = (GameObject)Resources.Load("proj/shot500"); // mage gauntlet
            var staffProjRend = staffProj.GetComponentInChildren<MeshRenderer>();
            staffProjRend.material = new Material(staffProjRend.material);
            staffProjRend.material.mainTexture = GadgetCoreAPI.LoadTexture2D("GauntStaffBullet.png");
            staffProj.AddComponent<CursorHomingProj>();
            var staffProjParticleRend = staffProj.GetComponentInChildren<ParticleSystemRenderer>();
            staffProjParticleRend.material = new Material(staffProjParticleRend.material);
            staffProjParticleRend.material.mainTexture = GadgetCoreAPI.LoadTexture2D("GauntStaffBulletTrail.png");


            Texture2D staffUseTex = GadgetCoreAPI.LoadTexture2D("GauntStaffUse.png");
            Texture2D staffInvTex = GadgetCoreAPI.LoadTexture2D("GauntStaffInv.png");
            staff = new ItemInfo(ItemType.WEAPON, "Shroomstick", "Somewhat follows the \n cursor. Scales with\nMAG/2 + FTH/2", staffInvTex, 20, new EquipStats(1, 1, 0, 0, 2, 2), HeldTex: staffUseTex);
            staff.SetWeaponInfo(new float[6] { 0, 0, 0, 0, 0.5f, 0.5f  }, (AudioClip)Resources.Load("au/i/i450"));
            staff.OnAttack += staff.CastGauntlet;
            staff.Register("Shroomstick");
            //Log("Staff proj id: " + staff.ProjectileID);
            GadgetCoreAPI.AddCustomResource("proj/shot" + staff.ProjectileID, staffProj);

            Texture2D armorBodyTex = GadgetCoreAPI.LoadTexture2D("AncientArmorBody.png");
            Texture2D armorInvTex = GadgetCoreAPI.LoadTexture2D("AncientArmorInv.png");
            Texture2D armorHandTex = GadgetCoreAPI.LoadTexture2D("AncientArmorHand.png");
            armor = new ItemInfo(ItemType.ARMOR, "Ancient Armor", "", armorInvTex, 20, new EquipStats(5, 3, 1, 1, 2, 2), BodyTex: armorBodyTex, ArmTex: armorHandTex); 
            armor.Register("Ancient Armor");


            //GadgetCoreAPI.AddCustomResource("wyvProj/wyvernCustom", wyvProj);
            //cannonProjMat = new Material(wyvProj.GetComponentInChildren<MeshRenderer>().material);
            //cannonProjMat.mainTexture = GadgetCoreAPI.LoadTexture2D("CannonBullet.png");
            //cannonProjParticleMat = new Material(wyvProj.GetComponentInChildren<ParticleSystemRenderer>().material);
            //cannonProjParticleMat.mainTexture = cannonProjMat.mainTexture;


            InukuWeapons.Log("Done.");
        }
    }
}