using System.Collections;
using UnityEngine;

namespace InukuWeapons.Weapons
{
    public static class FireSword
    {
        public static IEnumerator OnAttack(PlayerScript player)
        {
            InukuWeapons.attackingField.SetValue(player, true);
            InukuWeapons.canAttackField.SetValue(player, false);
            player.Animate(3);
            yield return new WaitForSeconds(0.3f);
            player.attackCube.SetActive(true);
            yield return new WaitForSeconds(0.2f);
            player.attackCube.SetActive(false);
            InukuWeapons.attackingField.SetValue(player, false);
            yield return new WaitForSeconds(0.1f);
            InukuWeapons.canAttackField.SetValue(player, true);
        }
    }
}
