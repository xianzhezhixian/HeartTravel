using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotDeadState : EnemyState
{
    protected Enemy_Robot robot;

    public RobotDeadState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Robot _robot)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.robot = _robot;
    }

    public override void Enter()
    {
        base.Enter();
        robot.SetZeroVelocity();
        robot.anim.speed = 0;
        robot.cd.enabled = false;
        robot.enabled = false;
        robot.rb.simulated = false;
        GameObject.Destroy(robot.gameObject, 3f);
    }
}