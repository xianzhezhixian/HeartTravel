using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdAttackState : EnemyState
{
    protected Enemy_Bird bird;
    private Vector3 diveDirection;
    private float diveTimer;

    public BirdAttackState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Bird _bird)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.bird = _bird;
    }

    public override void Enter()
    {
        base.Enter();
        diveTimer = 0.5f; // 俯冲持续时间

        if (PlayerManager.instance?.player != null)
        {
            Transform player = PlayerManager.instance.player.transform;
            // 直接朝玩家位置俯冲
            diveDirection = (player.position - bird.transform.position).normalized;
            AudioManager.instance?.PlaySFX(17);
        }
    }

    public override void Update()
    {
        base.Update();
        diveTimer -= Time.deltaTime;

        // 持续俯冲向玩家
        bird.SetVelocity(diveDirection.x * bird.attackSpeed, diveDirection.y * bird.attackSpeed);

        // 检测是否接近地面
        RaycastHit2D groundHit = Physics2D.Raycast(bird.transform.position, Vector2.down, bird.minFlyHeight, bird.whatIsGround);
        if (groundHit.collider != null)
        {
            // 接近地面，立即回到追逐状态
            stateMachine.ChangeState(bird.chaseState);
            return;
        }

        // 俯冲时间结束，回到追逐状态
        if (diveTimer <= 0)
        {
            stateMachine.ChangeState(bird.chaseState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        bird.lastTimeAttacked = Time.time;
        AudioManager.instance?.StopSFX(17);
    }
}