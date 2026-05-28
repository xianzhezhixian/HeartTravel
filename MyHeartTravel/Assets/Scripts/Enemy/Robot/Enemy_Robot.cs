using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Robot : Enemy
{
    #region ״̬
    public RobotIdleState idleState { get; private set; }
    public RobotChaseState chaseState { get; private set; }
    public RobotAttackState attackState { get; private set; }
    public RobotDeadState deadState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();
        idleState = new RobotIdleState(this, stateMachine, "Idle", this);
        chaseState = new RobotChaseState(this, stateMachine, "Move", this);
        attackState = new RobotAttackState(this, stateMachine, "Move", this);
        deadState = new RobotDeadState(this, stateMachine, "Idle", this);
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initalize(idleState);
    }

    protected override void Update()
    {
        base.Update();
    }

    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);
    }
}