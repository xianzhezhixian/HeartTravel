using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightStandUpState : EnemyState
{
    protected Enemy_Knight knight;
    private float standUpTimer = 1.5f;  // 起身动画持续时间

    public KnightStandUpState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Knight _knight)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.knight = _knight;
    }

    public override void Enter()
    {
        base.Enter();
        // 停止移动
        knight.SetZeroVelocity();
    }

    public override void Update()
    {
        base.Update();

        standUpTimer -= Time.deltaTime;

        // 起身动画结束后进入战斗状态
        if (standUpTimer <= 0 || triggerCalled)
        {
            stateMachine.ChangeState(knight.battleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}