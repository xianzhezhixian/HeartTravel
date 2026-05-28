using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightApproachState : EnemyState
{
    protected Enemy_Knight knight;
    protected Transform player;

    public KnightApproachState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Knight _knight)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.knight = _knight;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
        AudioManager.instance.PlaySFX(30, knight.transform);
    }

    public override void Update()
    {
        base.Update();

        if (player == null) return;

        // 朝玩家移动
        float direction = player.position.x - knight.transform.position.x;
        knight.SetVelocity(Mathf.Sign(direction) * knight.moveSpeed, knight.rb.linearVelocity.y);

        // 翻转朝向
        if ((direction > 0 && knight.facingDir < 0) || (direction < 0 && knight.facingDir > 0))
            knight.Flip();

        // 检查是否进入攻击范围
        float distanceToPlayer = Vector2.Distance(knight.transform.position, player.position);
        if (distanceToPlayer <= knight.attackRange)
        {
            stateMachine.ChangeState(knight.slashAttackState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        knight.SetZeroVelocity();
        AudioManager.instance.StopSFX(30);
    }
}