using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdIdleState : EnemyState
{
    protected Enemy_Bird bird;
    protected Transform player;

    public BirdIdleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Bird _bird)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.bird = _bird;
    }

    public override void Enter()
    {
        base.Enter();
        AudioManager.instance.PlaySFX(24, bird.transform);
        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();
        

        // ¼ì²âµ½Íæ¼Ò¾ÍÇÐ»»Îª×·Öð×´Ì¬
        if (Vector2.Distance(bird.transform.position, player.position) < bird.agroDistance)
        {
            stateMachine.ChangeState(bird.chaseState);
        }
    }
    public override void Exit()
    {
        base.Exit();
        AudioManager.instance?.StopSFX(24);
    }
}