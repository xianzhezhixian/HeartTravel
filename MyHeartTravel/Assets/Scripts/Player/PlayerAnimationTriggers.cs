using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTriggers : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();
 
    private void AnimationTrigger()
    {
        player.AnimationTrigger();
    }


    // 攻击检测（在动画事件中调用）
    public void CheckAttackCollision()
    {
        AudioManager.instance.PlaySFX(3);
        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in colliders)
        {
            // 检查是否是隐藏门
            HiddenDoor door = hit.GetComponent<HiddenDoor>();
            if (door != null)
            {
                // 对隐藏门造成一次攻击
                door.TakeDamage(1); // 每次攻击算1次
                continue;
            }

            // 检查是否是敌人
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                // 对敌人造成伤害，传入攻击者（玩家）
                EnemyStats targetStats = enemy.GetComponent<EnemyStats>();
                if (targetStats != null)
                {
                    player.stats.DoDamage(targetStats, transform);
                    AudioManager.instance.PlaySFX(21);
                    // 触发被动武器效果
                    player.playerStats.TriggerPassiveWeaponEffects(hit.transform);
                }
            }
        }
    }



}
