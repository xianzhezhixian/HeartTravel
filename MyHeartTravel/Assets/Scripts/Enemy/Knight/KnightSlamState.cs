using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightSlamState : EnemyState
{
    protected Enemy_Knight knight;
    private Transform player;
    private bool hasSlammed = false;

    public KnightSlamState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Knight _knight)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.knight = _knight;
    }

    public override void Enter()
    {
        base.Enter();
        hasSlammed = false;
        player = PlayerManager.instance.player.transform;

        // 传送到玩家头顶
        if (player != null)
        {
            Vector3 newPosition = player.position + Vector3.up * 5f;
            knight.transform.position = newPosition;
            AudioManager.instance.PlaySFX(26, knight.transform);
        }
    }

    public override void Update()
    {
        base.Update();

        // 在下劈动画中向下移动
        if (!hasSlammed)
        {
            knight.SetVelocity(0, -knight.jumpHeight * 1.5f);

            // 检测是否击中地面或玩家
            RaycastHit2D hit = Physics2D.Raycast(knight.transform.position, Vector2.down, 1f, knight.whatIsGround);
            if (hit.collider != null)
            {
                hasSlammed = true;
                knight.SetZeroVelocity();
            }
            AudioManager.instance.PlaySFX(29, knight.transform);
        }
        //// 下劈特效
        //if (knight.fx != null)
        //{
        //    knight.fx.CreateAfterImage(0.1f, 0.2f);
        //}

        // 下劈完成后回到战斗状态
        if (triggerCalled)
        {
            stateMachine.ChangeState(knight.battleState);
        }
    }

        
    

    public override void Exit()
    {
        base.Exit();
        AudioManager.instance.PlaySFX(28, knight.transform);
    }
}