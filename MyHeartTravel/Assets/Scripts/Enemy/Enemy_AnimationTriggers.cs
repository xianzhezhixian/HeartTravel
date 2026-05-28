using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_AnimationTriggers : MonoBehaviour
{
    private Enemy enemy => GetComponentInParent<Enemy>();

    private void AnimationTrigger()
    {
        enemy.AnimationFinishTrigger();
    }

    private void AttackTrigger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(enemy.attackCheck.position,enemy.attackCheckRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Player>() != null)
            {
                PlayerStats targetStats = hit.GetComponent<PlayerStats>();
                if (targetStats != null)
                {
                    enemy.stats.DoDamage(targetStats, transform);
                    AudioManager.instance.PlaySFX(22);
                }

            }

        }
    }

    // 专门为骑士下劈攻击添加的触发方法
    private void SlamAttackTrigger()
    {
        Enemy_Knight knight = enemy as Enemy_Knight;
        if (knight != null)
        {
            // 检测下劈范围内的玩家
            Collider2D[] colliders = Physics2D.OverlapCircleAll(knight.slamCheck.position, knight.slamCheckRadius);

            foreach (var hit in colliders)
            {
                if (hit.GetComponent<Player>() != null)
                {
                    PlayerStats targetStats = hit.GetComponent<PlayerStats>();
                    if (targetStats != null)
                    {

                        targetStats.TakeDamage(0,null);
                        //AudioManager.instance?.PlaySFX(23, knight.transform);
                    }
                }
            }
        }
    }

    private void OpenCounterWindow() => enemy.OpenCounterAttackWindow();
    private void CloseCounterWindow() => enemy.CloseCounterAttackWindow();
}
