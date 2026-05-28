using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAimSwordState : PlayerState
{
    private ISwordAimHandler currentAimHandler;

    public PlayerAimSwordState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        // 1. 获取当前武器的 Handler
        if (player.playerStats.currentWeapon != null)
        {
            foreach (ItemEffect effect in player.playerStats.currentWeapon.itemEffects)
            {
                if (effect is ISwordAimHandler handler)
                {
                    currentAimHandler = handler;
                    break;
                }
            }
        }

        // 2. 初始化瞄准点
        player.playerStats.InitAimDots();
    }

    public override void Exit()
    {
        base.Exit();
        player.playerStats.HideAimDots();
        player.StartCoroutine("BusyFor", .2f);
    }

    public override void Update()
    {
        base.Update();

        player.SetZeroVelocity();

        // 3. 实时更新点位置
        Vector2 aimDir = player.AimDirection().normalized;

        if (currentAimHandler != null)
        {
            // 使用 PlayerStats 更新瞄准点
            player.playerStats.UpdateAimDots(currentAimHandler, (Vector2)player.transform.position, aimDir, 1f);
        }

        if (Input.GetKeyUp(KeyCode.Mouse1))
        {
            player.playerStats.UseActiveWeapon();
            player.playerStats.HideAimDots();
            stateMachine.ChangeState(player.idleState);
        }

        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (player.transform.position.x > mousePosition.x && player.facingDir == 1)
            player.Flip();
        else if (player.transform.position.x < mousePosition.x && player.facingDir == -1)
            player.Flip();
    }


}