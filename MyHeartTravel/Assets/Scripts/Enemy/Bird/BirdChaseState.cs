using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdChaseState : EnemyState
{
    protected Enemy_Bird bird;
    protected Transform player;

    public BirdChaseState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Bird _bird)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.bird = _bird;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
        AudioManager.instance?.PlaySFX(24,bird.transform);
    }

    public override void Update()
    {
        base.Update();

        if (player == null) return;

        // 计算到玩家的方向
        Vector3 directionToPlayer = (player.position - bird.transform.position).normalized;

        // 直接飞向玩家，不保持高度差
        bird.SetVelocity(directionToPlayer.x * bird.chaseSpeed, directionToPlayer.y * bird.chaseSpeed);

        // 翻转朝向：根据玩家位置
        float distanceToPlayerX = player.position.x - bird.transform.position.x;
        if (distanceToPlayerX > 0 && bird.facingDir < 0)
        {
            bird.Flip();
        }
        else if (distanceToPlayerX < 0 && bird.facingDir > 0)
        {
            bird.Flip();
        }

        // 检查是否进入攻击范围
        float distanceToPlayer = Vector2.Distance(bird.transform.position, player.position);
        if (distanceToPlayer < bird.attackDistance)
        {
            if (CanAttack())
                stateMachine.ChangeState(bird.attackState);
        }

        // 如果玩家离开太远，回到空闲状态
        if (distanceToPlayer > bird.detectionRadius * 1.5f)
        {
            stateMachine.ChangeState(bird.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        AudioManager.instance?.StopSFX(24);
    }

    private bool CanAttack()
    {
        if (Time.time >= bird.lastTimeAttacked + bird.attackCooldown)
        {
            bird.attackCooldown = Random.Range(bird.minAttackCooldown, bird.maxAttackCooldown);
            return true;
        }
        return false;
    }
}