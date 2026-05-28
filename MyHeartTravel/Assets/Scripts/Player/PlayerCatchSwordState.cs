using UnityEngine; // 必须添加这一行！

public class PlayerCatchSwordState : PlayerState
{
    private Vector3 swordPosition;

    public PlayerCatchSwordState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public void SetSwordPosition(Vector3 position)
    {
        swordPosition = position;
    }

    public override void Enter()
    {
        base.Enter();

        // 添加空值检查
        if (player == null)
        {
            Debug.LogError("PlayerCatchSwordState.Enter: player 为 null！");
            return;
        }

        if (player.fx == null)
        {
            Debug.LogWarning("PlayerCatchSwordState.Enter: player.fx 为 null，跳过特效");
        }
        else
        {
            player.fx.PlayDustFX();
            player.fx.ScreenShake(player.fx.shakeSwordImpact);
        }

        // 检查 swordPosition 是否有效
        if (swordPosition == Vector3.zero)
        {
            Debug.LogWarning("PlayerCatchSwordState.Enter: swordPosition 未设置，使用玩家位置");
            swordPosition = player.transform.position;
        }

        if (player.transform.position.x > swordPosition.x && player.facingDir == 1)
            player.Flip();
        else if (player.transform.position.x < swordPosition.x && player.facingDir == -1)
            player.Flip();

        // 检查 rb 是否为 null
        if (rb == null)
        {
            Debug.LogError("PlayerCatchSwordState.Enter: rb 为 null！");
            return;
        }

        rb.linearVelocity = new Vector2(player.swordReturnImpact * -player.facingDir, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
        player.StartCoroutine("BusyFor", .1f);
    }

    public override void Update()
    {
        base.Update();
        if (triggerCalled)
            stateMachine.ChangeState(player.idleState);
    }
}