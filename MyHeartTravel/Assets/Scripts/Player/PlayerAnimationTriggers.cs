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

    private void AttackTrigger()
    {
        AudioManager.instance.PlaySFX(3);

        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);

        foreach(var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                EnemyStats _target = hit.GetComponent<EnemyStats>();

                if(_target != null)
                    player.stats.DoDamage(_target, transform);

            }
            
        }
    }

    // 攻击检测（在动画事件中调用）
    public void CheckAttackCollision()
    {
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
                }
            }
        }
    }


    private void ThrowSword()
    {
        SkillManager.instance.sword.CreateSword();
    }
}
