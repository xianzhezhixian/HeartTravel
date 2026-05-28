using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity
{
    [Header("攻击")]
    public Vector2[] attackMovement;
    public float counterAttackDuration = .2f;



    [Header("接触伤害检测")]
    public float contactRadius = 0.35f;   // 比角色略大一点
    public LayerMask enemyLayer;

    public bool isBusy { get;private set; }

    [Header("时间")]
    public float coyoteTime = 0.15f;
    public float jumpBufferTime = 0.1f;
    public float hangTimeGravity = 2f;

    [HideInInspector] public float coyoteTimer;
    [HideInInspector] public float jumpBufferTimer;


    [Header("运动")]
    public float moveSpeed = 8f;
    public float jumpForce;
    public float swordReturnImpact;
    private float defaultMoveSpeed;
    private float defaultJumpForce; 

    [Header("冲刺")]
    public float dashSpeed;
    public float dashDuration;
    private float defaultDashSpeed;
    public float dashCooldown = 3f; // 冲刺冷却时间
    private float dashCooldownTimer = 0f; // 冲刺冷却计时器



    public float dashDir { get; private set; }

    public PlayerStats playerStats { get; private set; }

    public GameObject sword { get; private set; }



    #region ״̬
    public PlayerStateMachine stateMachine { get; private set; }
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerAirState airState { get; private set; }
    public PlayerWallSlideState wallSlide { get; private set; }
    public PlayerWallJumpState wallJump { get; private set; }
    public PlayerDashState dashState { get; private set; }

    public PlayerPrimaryAttackState primaryAttack { get; private set; }
    public PlayerCounterAttackState counterAttack { get; private set; }

    public PlayerAimSwordState aimSword { get; private set; }
    public PlayerCatchSwordState catchSword { get; private set; }
    public PlayerDeadState deadState { get; private set; }
    #endregion  

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new PlayerStateMachine();
        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        jumpState = new PlayerJumpState(this, stateMachine, "Jump");
        airState  = new PlayerAirState(this, stateMachine, "Jump");
        dashState = new PlayerDashState(this, stateMachine, "Dash");
        wallSlide = new PlayerWallSlideState(this, stateMachine, "WallSlide");
        wallJump = new PlayerWallJumpState(this, stateMachine, "Jump");

        primaryAttack = new PlayerPrimaryAttackState(this, stateMachine, "Attack");
        counterAttack = new PlayerCounterAttackState(this, stateMachine, "CounterAttack");

        aimSword = new PlayerAimSwordState(this, stateMachine, "AimSword");
        catchSword = new PlayerCatchSwordState(this, stateMachine, "CatchSword");
        deadState = new PlayerDeadState(this, stateMachine, "Die");

    }
    protected override void Start()
    {
        base.Start();
        playerStats = GetComponent<PlayerStats>();

        stateMachine.Initialize(idleState);

        defaultMoveSpeed = moveSpeed;
        defaultJumpForce = jumpForce;
        defaultDashSpeed = dashSpeed;
        
    }

    protected override void Update()
    {
        if (!GameManager.instance.playerCanMove)
            return;

        if (Time.timeScale == 0)
            return;


        base.Update();
        stateMachine.currentState.Update();
        CheckForDashInput();
        CheckEnemyContact();

        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            TryGachaWeapon();
        }


        bool isGrounded = IsGroundedDetected();

     

        if (IsGroundedDetected())
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        if (isGrounded &&
            (stateMachine.currentState == airState ||
             stateMachine.currentState == wallSlide))
        {
            stateMachine.ChangeState(idleState);
        }


    }

    public Vector2 AimDirection()
    {
        Vector2 playerPosition = transform.position;
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mousePosition - playerPosition;
        return direction;
    }

    private void CheckEnemyContact()
    {
        if (playerStats.isInvincible || playerStats.isDead)
            return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            contactRadius,
            enemyLayer
        );

        if (hits.Length > 0)
        {
            // 随便取一个敌人即可
            Transform attacker = hits[0].transform;
            playerStats.TakeHeartDamage(attacker);
            AudioManager.instance.PlaySFX(23);
          
        }
    }




    public override bool IsGroundedDetected()
    {
        if (cd == null) return false;

        Vector2 boxCenter = new Vector2(
            cd.bounds.center.x,
            cd.bounds.min.y + 0.05f
        );

        Vector2 boxSize = new Vector2(
            cd.bounds.size.x * 0.35f,
            0.08f
        );

        RaycastHit2D hit = Physics2D.BoxCast(
            boxCenter,
            boxSize,
            0f,
            Vector2.down,
            0.08f,
            whatIsGround
        );

        return hit.collider != null;
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        //永远先画，不依赖 cd
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, contactRadius);


        if (cd == null) return;

        Gizmos.color = Color.cyan;
        Vector2 boxCenter = new Vector2(cd.bounds.center.x, cd.bounds.min.y + 0.05f);
        Vector2 boxSize = new Vector2(cd.bounds.size.x * 0.35f, 0.08f);

        Gizmos.DrawWireCube(boxCenter, boxSize);
        Gizmos.DrawLine(boxCenter, boxCenter + Vector2.down * 0.08f);

    }

    private void TryGachaWeapon()
    {
        if (WeaponGachaManger.instance == null)
            return;

        WeaponGachaManger.instance.GachaWeapon();
    }
    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        moveSpeed = moveSpeed * (1 - _slowPercentage);
        jumpForce = jumpForce * (1 - _slowPercentage);
        dashSpeed = dashSpeed * (1 - _slowPercentage);
        anim.speed = anim.speed * (1 - _slowPercentage);

        Invoke("ReturnDefualtSpeed", _slowDuration);
    }

    protected override void ReturnDefualtSpeed()
    {
        base.ReturnDefualtSpeed();
        moveSpeed = defaultMoveSpeed;
        jumpForce = defaultJumpForce;
        dashSpeed = defaultDashSpeed;
    }

    public void AssignNewSword(GameObject _newSword)
    {
        sword =_newSword;
    }

    public void CatchTheSword()
    {
        if (sword == null) return;

        // 在销毁前获取剑的位置
        Vector3 swordPosition = sword.transform.position;

        // 将位置传递给状态
        catchSword.SetSwordPosition(swordPosition);

        // 销毁剑
        Destroy(sword);
        sword = null; // 清空引用

        // 切换到接剑状态
        stateMachine.ChangeState(catchSword);
    }



    public IEnumerator BusyFor(float _seconds)
    {
        isBusy = true;
        
        yield return new WaitForSeconds(_seconds);
        
        isBusy = false;
    }
    public void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();
    
    private void CheckForDashInput()
    {
        if(IsWallDetected())
            return;
        // 检查冲刺冷却时间
        if (dashCooldownTimer > 0)
        {
            // 冲刺还在冷却中，不能冲刺
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            
            dashDir =Input.GetAxisRaw("Horizontal");
        
            if (dashDir != 0)
            {
                dashCooldownTimer = dashCooldown; // 设置冷却时间
                stateMachine.ChangeState(dashState);
            }
        }

    }

    public override void Die()
    {
        base.Die();

        stateMachine.ChangeState(deadState);
    }

}
