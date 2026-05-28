public class PlayerWallJumpState : PlayerState
{
    public PlayerWallJumpState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName)
        : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer = .4f;

        //初始方向跳离墙，但不锁死
        float dir = -player.facingDir;
        player.SetVelocity(dir * player.moveSpeed * 0.8f, player.jumpForce);
    }

    public override void Update()
    {
        base.Update();

        // 空中转向（关键）
        if (xInput != 0)
        {
            player.FlipController(xInput);
        }

        if (stateTimer < 0)
            stateMachine.ChangeState(player.airState);

        if (player.IsGroundedDetected())
            stateMachine.ChangeState(player.idleState);
    }
}