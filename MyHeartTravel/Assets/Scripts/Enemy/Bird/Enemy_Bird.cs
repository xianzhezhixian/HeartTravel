using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Bird : Enemy
{
    #region 状态
    public BirdIdleState idleState { get; private set; }
    public BirdChaseState chaseState { get; private set; }
    public BirdAttackState attackState { get; private set; }
    public BirdDeadState deadState { get; private set; }
    #endregion

    [Header("飞行设置")]
    public float patrolSpeed = 2f;         // 巡逻速度
    public float chaseSpeed = 4f;          // 追逐速度
    public float attackSpeed = 8f;         // 攻击速度（俯冲）
    public float minFlyHeight = 1f;       // 最小飞行高度（防止撞地）
    public float obstacleCheckRadius = 0.5f; // 障碍物检测半径
    public float flipThreshold = 0.1f;    // 翻转阈值

    private Vector3 originalPosition;      // 原始位置
    private Vector3 patrolTarget;          // 巡逻目标点

    protected override void Awake()
    {
        base.Awake();


        idleState = new BirdIdleState(this, stateMachine, "Move", this);
        chaseState = new BirdChaseState(this, stateMachine, "Move", this);
        attackState = new BirdAttackState(this, stateMachine, "Move", this);
        deadState = new BirdDeadState(this, stateMachine, "Move", this);
    }

    protected override void Start()
    {
        base.Start();

        originalPosition = transform.position;
        SetNewPatrolTarget();
        stateMachine.Initalize(idleState);
    }

    protected override void Update()
    {
        base.Update();

        if (stateMachine.currentState == idleState)
        {
            PatrolMovement();
        }

        // 防止飞行敌人撞到地面
        PreventGroundCollision();
    }

    private void PatrolMovement()
    {
        // 检测前方是否有障碍物
        CheckForObstacleAhead();

        Vector3 direction = (patrolTarget - transform.position).normalized;
        SetVelocity(direction.x * patrolSpeed, direction.y * patrolSpeed);

        if (Vector3.Distance(transform.position, patrolTarget) < 0.5f)
        {
            SetNewPatrolTarget();
        }

        // 翻转朝向：根据移动方向
        if (Mathf.Abs(direction.x) > flipThreshold)
        {
            if ((direction.x > 0 && facingDir < 0) || (direction.x < 0 && facingDir > 0))
                Flip();
        }
    }

    public override void Die()
    {
        base.Die();
        stateMachine.ChangeState(deadState);
    }

    private void CheckForObstacleAhead()
    {
        // 检测前方是否有障碍物
        Vector3 checkPosition = transform.position + new Vector3(facingDir * 0.5f, 0, 0);
        Collider2D obstacle = Physics2D.OverlapCircle(checkPosition, obstacleCheckRadius, whatIsGround);

        if (obstacle != null)
        {
            // 遇到障碍物，向上飞
            SetNewPatrolTargetUpward();
        }
    }

    private void SetNewPatrolTarget()
    {
        float randomX = originalPosition.x + Random.Range(-5f, 5f);
        float randomY = originalPosition.y + Random.Range(-2f, 2f);
        randomY = Mathf.Max(randomY, originalPosition.y + minFlyHeight);
        patrolTarget = new Vector3(randomX, randomY, originalPosition.z);
    }

    private void SetNewPatrolTargetUpward()
    {
        float randomX = originalPosition.x + Random.Range(-5f, 5f);
        float randomY = originalPosition.y + Random.Range(2f, 4f);
        patrolTarget = new Vector3(randomX, randomY, originalPosition.z);
    }

    private void PreventGroundCollision()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, minFlyHeight, whatIsGround);
        if (hit.collider != null)
        {
            // 直接设置刚体速度向上
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 2f);
        }
    }

    public override bool IsGroundedDetected() => true;
    public override bool IsWallDetected() => false;

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, agroDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * minFlyHeight);

        Gizmos.color = Color.blue;
        Vector3 checkPosition = transform.position + new Vector3(facingDir * 0.5f, 0, 0);
        Gizmos.DrawWireSphere(checkPosition, obstacleCheckRadius);
    }
}