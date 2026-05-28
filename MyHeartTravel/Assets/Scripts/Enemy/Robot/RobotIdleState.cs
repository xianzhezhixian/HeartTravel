using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotIdleState : EnemyState
{
    protected Enemy_Robot robot;
    protected Transform player;

    public RobotIdleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Robot _robot)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.robot = _robot;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
        robot.SetZeroVelocity();
    }

    public override void Update()
    {
        base.Update();

        if (robot.IsPlayerDetected() ||
            Vector2.Distance(robot.transform.position, player.position) < robot.agroDistance)
        {
            stateMachine.ChangeState(robot.chaseState);
        }
    }
}