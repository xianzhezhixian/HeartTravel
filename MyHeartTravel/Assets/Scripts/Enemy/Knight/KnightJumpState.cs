using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightJumpState : EnemyState
{
    protected Enemy_Knight knight;
    private bool hasJumped = false;
    private bool isDisappearing = false;
    private float disappearTimer = 0.5f;

    public KnightJumpState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Knight _knight)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.knight = _knight;
    }

    public override void Enter()
    {
        base.Enter();
        hasJumped = false;
        isDisappearing = false;
        knight.ResetJumpCooldown();
        AudioManager.instance.PlaySFX(25,knight.transform);
    }

    public override void Update()
    {
        base.Update();

        if (!hasJumped)
        {
            // 向上跳跃
            knight.SetVelocity(0, knight.jumpHeight);
            hasJumped = true;
        }

        // 当达到最高点开始消失
        if (knight.rb.linearVelocity.y <= 0 && !isDisappearing)
        {
            isDisappearing = true;
            disappearTimer = 0.5f;

            // 消失效果
            knight.SlowEntityBy(1f, 0.5f); // 完全减速
            knight.anim.speed = 0;
        }

        // 消失后准备下劈
        if (isDisappearing)
        {
            disappearTimer -= Time.deltaTime;
            if (disappearTimer <= 0)
            {
                stateMachine.ChangeState(knight.slamState);
            }
        }
    }

    public override void Exit()
    {
        base.Exit();
        knight.anim.speed = 1;
    }
}