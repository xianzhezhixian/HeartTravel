using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotChaseState : EnemyState
{
    protected Enemy_Robot robot;
    protected Transform player;
    private int moveDir;

    public RobotChaseState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Robot _robot)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.robot = _robot;
    }

    public override void Enter()
    {
        base.Enter();
        player = PlayerManager.instance.player.transform;
    }

    public override void Update()
    {
        base.Update();

        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(robot.transform.position, player.position);

        if (player.GetComponent<PlayerStats>().isDead)
        {
            stateMachine.ChangeState(robot.idleState);
            return;
        }

        if (distanceToPlayer < robot.attackDistance)
        {
            if (CanAttack())
            {
                stateMachine.ChangeState(robot.attackState);
                return;

            }
        }

        if (player.position.x > robot.transform.position.x)
            moveDir = 1;
        else
            moveDir = -1;

        if ((moveDir > 0 && robot.facingDir < 0) || (moveDir < 0 && robot.facingDir > 0))
            robot.Flip();

        robot.SetVelocity(robot.moveSpeed * moveDir, rb.linearVelocity.y);

        if (!robot.IsPlayerDetected() && distanceToPlayer > robot.detectionRadius * 1.5f)
        {
            stateMachine.ChangeState(robot.idleState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        robot.SetZeroVelocity();
    }

    private bool CanAttack()
    {
        if (Time.time >= robot.lastTimeAttacked + robot.attackCooldown)
        {
            robot.attackCooldown = Random.Range(robot.minAttackCooldown, robot.maxAttackCooldown);
            return true;
        }
        return false;
    }
}