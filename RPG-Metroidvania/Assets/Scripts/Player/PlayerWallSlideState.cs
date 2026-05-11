using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWallSlideState : PlayerState
{
    public PlayerWallSlideState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }
    public int facingDir;
    public override void Enter()
    {
        base.Enter();
        facingDir = player.facingDir;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(Input.GetKeyDown(KeyCode.Space))
        {
            stateMachine.ChangeState(player.wallJump);
            return;
        }

        if(xInput!=0 && facingDir != xInput)
            stateMachine.ChangeState(player.idleState);
        if(yInput < 0)
            rb.velocity = new Vector2(0, rb.velocity.y);
        else
            rb.velocity = new Vector2(0, rb.velocity.y*.7f);
        if (player.IsGroundedDetected())
            stateMachine.ChangeState(player.idleState);
        if (!player.IsWallDetected())
            stateMachine.ChangeState(player.airState);
       
    }
}
