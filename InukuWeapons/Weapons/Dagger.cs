using System.Collections;
using UnityEngine;

namespace InukuWeapons.Weapons
{
    public static class Dagger
    {
        public static IEnumerator OnAttack(PlayerScript player)
        {
            InukuWeapons.attackingField.SetValue(player, true);
            InukuWeapons.canAttackField.SetValue(player, false);
            player.Animate(5);
            var col = player.attackCube3.GetComponent<BoxCollider>();
            col.size = new Vector3(1.8f, 1f, 1f);
            col.center = new Vector3(-0.9f, 0f, 0f);
            yield return new WaitForSeconds(0.3f);
            player.attackCube3.SetActive(true);
            yield return new WaitForSeconds(0.2f);
            player.attackCube3.SetActive(false);
            col.size = new Vector3(3, 1, 1);
            col.center = new Vector3(-1.5f, 0, 0);
            InukuWeapons.attackingField.SetValue(player, false);
            yield return new WaitForSeconds(0.1f);
            InukuWeapons.canAttackField.SetValue(player, true);
        }
    }
}
