using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    private float leaveGroundTimer;
    private bool wasGrounded;

    public PlayerGroundedState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        leaveGroundTimer = 0.08f; // 离开地面的缓冲时间（80ms）
        wasGrounded = true;
        player.SetZeroVelocity(); // 落地立刻停

    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        bool isGrounded = player.IsGroundedDetected();

        // 只要还在地面，就刷新缓冲
        if (isGrounded)
        {
            leaveGroundTimer = 0.02f;
            wasGrounded = true;
        }
        else if (wasGrounded)
        {
            // 刚离开地面，不立刻切换
            leaveGroundTimer -= Time.deltaTime;
            if (leaveGroundTimer <= 0)
            {
                wasGrounded = false;
                stateMachine.ChangeState(player.airState);
                return;
            }
        }

        // 跳跃输入（必须在地面才能跳）
        if (Input.GetKeyDown(KeyCode.Space))
        {
            player.jumpBufferTimer = player.jumpBufferTime;
        }

        if (player.jumpBufferTimer > 0 && player.coyoteTimer > 0)
        {
            stateMachine.ChangeState(player.jumpState);
            player.jumpBufferTimer = 0;
            player.coyoteTimer = 0;
            return;
        }
        else
        {
            player.jumpBufferTimer -= Time.deltaTime;
        }



        // 修改这里：使用 PlayerStats 的方法检查是否装备了剑类武器
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            if (!HasNoSword())
            {
                // 剑还在手里，返回剑
                player.sword.GetComponent<Sword>().ReturnSword();
            }
            else if (!player.playerStats.HasSwordWeaponEquipped())
            {
                // 没有装备剑类武器
                player.fx.CreatePopUpText("need sword");
            }
            else
            {
                // 可以进入瞄准状态
                stateMachine.ChangeState(player.aimSword);
            }
        }

        if (Input.GetKeyDown(KeyCode.Q))
            stateMachine.ChangeState(player.counterAttack);

        if(Input.GetKeyDown(KeyCode.Mouse0))
            stateMachine.ChangeState(player.primaryAttack);

    }

    private bool HasNoSword()
    {
        if(!player.sword)
        {
            return true;
        }
        player.sword.GetComponent<Sword>().ReturnSword();
        return false;
    }
}
