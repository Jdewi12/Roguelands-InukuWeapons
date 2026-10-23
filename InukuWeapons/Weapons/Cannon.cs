using GadgetCore.API;
using System.Collections;
using UnityEngine;

namespace InukuWeapons.Weapons
{
    public static class Cannon
    {
        public static IEnumerator OnAttack(PlayerScript player)
        {
            InukuWeapons.attackingField.SetValue(player, true);
            InukuWeapons.canAttackField.SetValue(player, false);
            //NetworkPlayerN networkPlayerN = (NetworkPlayerN)networkPlayerNField.GetValue(player);
            //Animation anim = (Animation)animField.GetValue(networkPlayerN);
            //anim["g1"].speed = 1.5f;
            player.GetComponent<AudioSource>().PlayOneShot((AudioClip)Resources.Load("Au/shoot"), Menuu.soundLevel / 10f);
            player.Animate(4);
            int dmg = InukuWeapons.cannon.GetDamage(player);
            yield return new WaitForSeconds(0.3f);
            bool isCrit = InukuWeapons.cannon.TryCrit(player);
            if (isCrit)
            {
                dmg = InukuWeapons.cannon.MultiplyCrit(player, dmg);
                player.GetComponent<AudioSource>().PlayOneShot(player.critSound, Menuu.soundLevel / 10f);
                UnityEngine.Object.Instantiate(player.crit, player.transform.position, Quaternion.identity);
            }
            Vector3 vector = GadgetCoreAPI.GetCursorPos() - player.transform.position;
            Package2 value = new Package2(vector, dmg, 450, PlayerGearModsTracker.GetGearMods(player)[10]);
            InstantiateProjectile(player, value);
            if ((bool)InukuWeapons.tripleField.GetValue(player))
            {
                player.StartCoroutine(TripleShot(player, value, isCrit));
            }
            yield return new WaitForSeconds(0.3f);
            //anim["g1"].speed = 1f;
            InukuWeapons.attackingField.SetValue(player, false);
            yield return new WaitForSeconds(0.1f);
            InukuWeapons.canAttackField.SetValue(player, true);
            yield break;
        }


        static IEnumerator TripleShot(PlayerScript player, Package2 value, bool isCrit)
        {
            InukuWeapons.tripleField.SetValue(player, false);
            player.GetComponent<NetworkView>().RPC("TripleOff", RPCMode.All, new object[0]);
            for (int i = 0; i < 2; i++)
            {
                yield return new WaitForSeconds(0.2f);
                if (isCrit)
                    player.GetComponent<AudioSource>().PlayOneShot(player.critSound, Menuu.soundLevel / 10f);
                value.dir = Camera.main.ScreenToWorldPoint(Input.mousePosition) - player.transform.position;
                InstantiateProjectile(player, value);
            }
        }


        static void InstantiateProjectile(PlayerScript player, Package2 value)
        {
            player.GetComponent<AudioSource>().PlayOneShot(InukuWeapons.cannon.AttackSound, Menuu.soundLevel / 10f);
            Vector3 shotPos = player.shot.transform.position;
            GameObject projObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("proj/shot400"), shotPos, Quaternion.identity);
            ProjSkin(projObject);
            projObject.SendMessage("Set", value);
            GadgetCoreAPI.CallCustomRPC("Net_Cannon_OnAttack", RPCMode.Server, shotPos.x, shotPos.y, value.damage, value.dir.x, value.dir.y, value.projRange);
        }


        public static void Net_InstantiateProjectile(object[] data)
        {
            Vector3 shotPos = new Vector3((float)data[0], (float)data[1], 0);
            float damage = (float)data[2];
            float dirX = (float)data[3];
            float dirY = (float)data[4];
            float range = (float)data[5];
            Package2 value = new Package2(new Vector3(dirX, dirY, 0), damage, 400, range);
            GameObject projObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("proj/shot400"), shotPos, Quaternion.identity);
            ProjSkin(projObject);
            projObject.SendMessage("Set", value);
        }


        static void ProjSkin(GameObject proj)
        {
            Projectile projScript = proj.GetComponent<Projectile>();
            projScript.speed *= 1.5f;
            //projObject.transform.localScale = new Vector3(projObject.transform.localScale.x * 1f, projObject.transform.localScale.y * 1f, projObject.transform.localScale.z);
            proj.GetComponent<BoxCollider>().size = new Vector3(2f, 2f, 1);
            proj.GetComponentInChildren<MeshRenderer>().material = InukuWeapons.cannonProjMat;
            var particleMain = proj.GetComponentInChildren<ParticleSystem>().main;
            particleMain.startSize = 1f;
            var particleRenderer = proj.GetComponentInChildren<ParticleSystemRenderer>();
            particleRenderer.material = InukuWeapons.cannonProjParticleMat;

            /* What is this??
            InstanceTracker.PlayerScript.GetComponent<AudioSource>().PlayOneShot((AudioClip)Resources.Load("Au/plasma1"), Menuu.soundLevel / 10f);
            int damage = InstanceTracker.GameScript.GetFinalStat(3) * 2;
            Vector3 vector = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            PackPlasma value = new PackPlasma(damage, vector);
            GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("proj/plasma"), InstanceTracker.PlayerScript.shot.transform.position, Quaternion.identity);
            gameObject.SendMessage("Plasma2", value);
            InstanceTracker.PlayerScript.GetComponent<NetworkView>().RPC("ShootSpecial", RPCMode.Others, new object[]
            {
            1001,
            vector,
            damage
            });
            */
        }
    }
}
