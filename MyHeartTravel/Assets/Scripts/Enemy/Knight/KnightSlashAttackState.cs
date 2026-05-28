using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightSlashAttackState : EnemyState
{
    protected Enemy_Knight knight;

    public KnightSlashAttackState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Knight _knight)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.knight = _knight;
    }

    public override void Enter()
    {
        base.Enter();

        knight.ResetAttackCooldown();

        // Í£Ö¹ÒÆ¶¯
        knight.SetZeroVelocity();

        // ²¥·Å¹¥»÷ÒôÐ§
        AudioManager.instance?.PlaySFX(29, knight.transform);
    }

    public override void Update()
    {
        base.Update();

        if (triggerCalled)
        {
            stateMachine.ChangeState(knight.battleState);
        }

    }


    public override void Exit()
    {
        base.Exit();
    }
}