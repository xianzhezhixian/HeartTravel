using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : PlayerState
{
    public PlayerJumpState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, player.jumpForce);
        //AudioManager.instance.PlaySFX(20);
        AudioManager.instance.PlaySFX(17);

    }

    public override void Exit()
    {
        base.Exit();
        AudioManager.instance.PlaySFX(16);
    }

    public override void Update()
    {
        base.Update();

        if (xInput != 0)
            player.SetVelocity(xInput * player.moveSpeed * 0.8f, rb.linearVelocity.y);
        if (rb.linearVelocity.y < 0|| player.IsWallDetected())
            stateMachine.ChangeState(player.airState);
    }
}
