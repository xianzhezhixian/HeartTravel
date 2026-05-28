using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Knight : Enemy
{
    #region 状态
    public KnightPrayState prayState { get; private set; }
    public KnightStandUpState standUpState { get; private set; }
    public KnightBattleState battleState { get; private set; }
    public KnightApproachState approachState { get; private set; }
    public KnightSlashAttackState slashAttackState { get; private set; }
    public KnightJumpState jumpState { get; private set; }
    public KnightSlamState slamState { get; private set; }
    public KnightHurtState hurtState { get; private set; }
    public KnightDeadState deadState { get; private set; }
    #endregion

    public Transform slamCheck;

    [Header("BOSS 设置")]
    public float detectionRange = 10f;      // 检测玩家范围
    public float attackRange = 2f;         // 攻击范围
    public float jumpHeight = 8f;          // 跳跃高度
    public float slamCheckRadius = 3f;    // 下劈伤害半径
    public int secondPhaseHealthThreshold = 50; // 第二阶段血量阈值（百分比）

    [Header("战斗参数")]
    public float jumpCooldown = 5f;
    public float slamDamage = 30;

    [HideInInspector] public bool isInBattle = false;
    [HideInInspector] public bool isInSecondPhase = false;
    [HideInInspector] public Transform player;
    [HideInInspector] public BossIdentifier bossIdentifier;

    private float lastAttackTime;
    private float lastJumpTime;

    protected override void Awake()
    {
        base.Awake();

        // 初始化状态
        prayState = new KnightPrayState(this, stateMachine, "Pray", this);
        standUpState = new KnightStandUpState(this, stateMachine, "StandUp", this);
        battleState = new KnightBattleState(this, stateMachine, "Idle", this);
        approachState = new KnightApproachState(this, stateMachine, "Move", this);
        slashAttackState = new KnightSlashAttackState(this, stateMachine, "SlashAttack", this);
        jumpState = new KnightJumpState(this, stateMachine, "Jump", this);
        slamState = new KnightSlamState(this, stateMachine, "Slam", this);
        hurtState = new KnightHurtState(this, stateMachine, "Hurt", this); // 使用祈祷动画
        deadState = new KnightDeadState(this, stateMachine, "Dead", this);

        bossIdentifier = GetComponent<BossIdentifier>();
    }

    protected override void Start()
    {
        base.Start();

        player = PlayerManager.instance.player.transform;
        stateMachine.Initalize(prayState);

    }

    protected override void Update()
    {
        base.Update();

        // 使用基类的 IsPlayerDetected 方法
        if (!isInBattle && player != null)
        {
            if (IsPlayerDetected())
            {
                isInBattle = true;
                stateMachine.ChangeState(standUpState);
            }
        }

    }

    public void EnterSecondPhase()
    {
        isInSecondPhase = true;
        // 第二阶段增强属性
        moveSpeed *= 1.2f;
        attackCooldown *= 0.8f;

        //// 播放第二阶段特效
        //if (fx != null)
        //{
        //    fx.StartCoroutine(fx.FlashFX());
        //}
    }

    public bool CanAttack()
    {
        return Time.time >= lastAttackTime + attackCooldown;
    }

    public void ResetAttackCooldown()
    {
        lastAttackTime = Time.time;
    }

    public bool CanJump()
    {
        return Time.time >= lastJumpTime + jumpCooldown;
    }

    public void ResetJumpCooldown()
    {
        lastJumpTime = Time.time;
    }

    public override void Die()
    {
        base.Die();

        stateMachine.ChangeState(deadState);
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        // 只绘制 BOSS 特有的检测范围
        if (slamCheck != null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(slamCheck.position, slamCheckRadius);
        }

        // 绘制检测范围（黄色）
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // 绘制攻击范围（红色）
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}