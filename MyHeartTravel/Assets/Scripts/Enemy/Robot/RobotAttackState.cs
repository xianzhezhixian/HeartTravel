using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotAttackState : EnemyState
{
    protected Enemy_Robot robot;

    public RobotAttackState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Robot _robot)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.robot = _robot;
    }

    public override void Enter()
    {
        base.Enter();

        // 继续向玩家移动（撞击）
        if (PlayerManager.instance?.player != null)
        {
            Transform player = PlayerManager.instance.player.transform;
            int moveDir = player.position.x > robot.transform.position.x ? 1 : -1;

            // 面向玩家
            if ((moveDir > 0 && robot.facingDir < 0) || (moveDir < 0 && robot.facingDir > 0))
                robot.Flip();

            // 加速撞击（比平时更快）
            robot.SetVelocity(robot.moveSpeed * moveDir * 1.5f, rb.linearVelocity.y);
        }
    }

    public override void Update()
    {
        base.Update();

        // 等待动画/状态持续时间后回到追逐状态
        if (stateTimer < 0)
        {
            stateMachine.ChangeState(robot.chaseState);
        }
    }

    public override void Exit()
    {
        base.Exit();
        robot.lastTimeAttacked = Time.time;
        robot.SetZeroVelocity(); // 停止撞击
    }
}