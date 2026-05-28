using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightPrayState : EnemyState
{
    protected Enemy_Knight knight;

    public KnightPrayState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Knight _knight)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.knight = _knight;
    }

    public override void Enter()
    {
        base.Enter();

        // Í£Ö¹ÒÆ¶¯
        knight.SetZeroVelocity();
    }

    public override void Update()
    {
        base.Update();

    }

    public override void Exit()
    {
        base.Exit();
    }
}