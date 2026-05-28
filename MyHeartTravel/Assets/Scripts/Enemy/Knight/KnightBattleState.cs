using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightBattleState : EnemyState
{
    protected Enemy_Knight knight;
    protected Transform player;
    private bool hasTriggeredHurt = false;  // 新增：防止重复触发

    public KnightBattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Knight _knight)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.knight = _knight;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();

        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(knight.transform.position, player.position);

        // 根据距离决定行为
        if (distanceToPlayer <= knight.attackDistance)
        {
            // 在攻击范围内，进行攻击
            if (knight.CanAttack())
            {
                stateMachine.ChangeState(knight.slashAttackState);
            }
        }
        else if (distanceToPlayer <= knight.detectionRadius)
        {
            // 在检测范围内但不在攻击范围内，接近玩家
            stateMachine.ChangeState(knight.approachState);
        }

        // 随机跳跃攻击（第二阶段更频繁）
        if (knight.CanJump() && Random.value < (knight.isInSecondPhase ? 0.4f : 0.2f))
        {
            stateMachine.ChangeState(knight.jumpState);
        }

        // 检查血量是否低于阈值
        EnemyStats stats = knight.GetComponent<EnemyStats>();
        if (stats != null && !hasTriggeredHurt)
        {
            float healthPercent = (float)stats.currentHealth / stats.GetMaxHealthValue() * 100f;
            if (healthPercent <= knight.secondPhaseHealthThreshold)
            {
                Debug.Log("进入hurt");
                hasTriggeredHurt = true;  // 设置标志，防止重复触发
                stateMachine.ChangeState(knight.hurtState);
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}