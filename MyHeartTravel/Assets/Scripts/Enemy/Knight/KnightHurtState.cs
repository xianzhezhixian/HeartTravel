using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightHurtState : EnemyState
{
    protected Enemy_Knight knight;
    private float hurtTimer = 2f;

    public KnightHurtState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Knight _knight)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.knight = _knight;
    }

    public override void Enter()
    {
        base.Enter();
        hurtTimer = 2f;
        Debug.Log("Knight Hurt State Enter");

        // 停止移动
        knight.SetZeroVelocity();

        // 受伤特效
        if (knight.fx != null)
        {
            knight.fx.StartCoroutine(knight.fx.FlashFX());
        }
    }

    public override void Update()
    {
        base.Update();

        hurtTimer -= Time.deltaTime;

        // 受伤状态结束后回到战斗状态
        if (hurtTimer <= 0)
        {
            stateMachine.ChangeState(knight.battleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}