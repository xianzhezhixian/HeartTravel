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

        //  ��Ծ����
        if (Input.GetKeyDown(KeyCode.Space))
        {
            stateMachine.ChangeState(player.wallJump);
            return;
        }

        //  �뿪ǽ
        if (!player.IsWallDetected() && !player.IsGroundedDetected())
        {
            stateMachine.ChangeState(player.airState);
            return;
        }

        //  ���
        if (player.IsGroundedDetected() && !Input.GetKeyDown(KeyCode.Space))
        {
            stateMachine.ChangeState(player.idleState);
            return;
        }

        //  ƽ���»�
        float slideSpeed = yInput < 0 ? -3f : -1.5f;
        rb.linearVelocity = new Vector2(0, Mathf.Max(rb.linearVelocity.y, slideSpeed));

    }
}
