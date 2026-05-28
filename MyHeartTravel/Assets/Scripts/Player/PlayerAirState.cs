using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirState : PlayerState
{
    public PlayerAirState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (player.IsWallDetected() && !player.IsGroundedDetected())
        {
            stateMachine.ChangeState(player.wallSlide);
            return;
        }
        if (xInput != 0)
        {
            float targetX = xInput * player.moveSpeed * 0.8f;
            player.SetVelocitySmooth(targetX, 12f);
            player.FlipController(xInput);
        }

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (player.hangTimeGravity - 1) * Time.deltaTime;
        }
    }
}
