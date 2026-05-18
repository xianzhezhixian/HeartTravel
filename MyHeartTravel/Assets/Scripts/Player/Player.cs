using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity
{
    [Header("攻击细节")]
    public Vector2[] attackMovement;
    public float counterAttackDuration = .2f;
   
    public bool isBusy { get;private set; }

    [Header("跳跃手感优化")]
    public float coyoteTime = 0.15f;
    public float jumpBufferTime = 0.1f;
    public float hangTimeGravity = 2f;

    [HideInInspector] public float coyoteTimer;
    [HideInInspector] public float jumpBufferTimer;


    [Header("移动信息")]
    public float moveSpeed = 8f;
    public float jumpForce;
    public float swordReturnImpact;
    private float defaultMoveSpeed;
    private float defaultJumpForce; 

    [Header("冲刺信息")]
    public float dashSpeed;
    public float dashDuration;
    private float defaultDashSpeed;
    public float dashDir { get; private set; }

    public PlayerStats playerStats { get; private set; }

    public SkillManager skill { get; private set; }
    public GameObject sword { get; private set; }



    #region 状态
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
    public PlayerBlackholeState blackHole { get; private set; }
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
        blackHole = new PlayerBlackholeState(this, stateMachine, "Jump");
        deadState = new PlayerDeadState(this, stateMachine, "Die");

    }
    protected override void Start()
    {
        base.Start();
        playerStats = GetComponent<PlayerStats>();
        skill = SkillManager.instance;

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

        if (Input.GetKeyDown(KeyCode.X))
        {
            TryGachaWeapon();
        }

        if (Input.GetKeyDown(KeyCode.F) && skill.crystal.crystalUnlocked)
            skill.crystal.CanUseSkill();

        bool isGrounded = IsGroundedDetected();

     

        // 只管理 Coyote Time
        if (IsGroundedDetected())
            coyoteTimer = coyoteTime;
        else
            coyoteTimer -= Time.deltaTime;

        //只要在空中 & 落地 → 进 Grounded
        if (isGrounded &&
            (stateMachine.currentState == airState ||
             stateMachine.currentState == wallSlide))
        {
            stateMachine.ChangeState(idleState);
        }


    }

    public override bool IsGroundedDetected()
    {
        if (cd == null) return false;

        Vector2 boxCenter = new Vector2(
            cd.bounds.center.x,
            cd.bounds.min.y + 0.05f
        );

        // 更窄、更短
        Vector2 boxSize = new Vector2(
            cd.bounds.size.x * 0.35f,
            0.08f
        );

        RaycastHit2D hit = Physics2D.BoxCast(
            boxCenter,
            boxSize,
            0f,
            Vector2.down,
            0.08f, // 原来是 0.15
            whatIsGround
        );

        return hit.collider != null;
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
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
        stateMachine.ChangeState(catchSword);
        Destroy(sword);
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

        if(skill.dash.dashUnlocked == false)
            return;
        
        if (Input.GetKeyDown(KeyCode.LeftShift)&& skill.dash.CanUseSkill())
        {
            
            dashDir =Input.GetAxisRaw("Horizontal");
        
            if (dashDir != 0)
                stateMachine.ChangeState(dashState);
        }

    }

    public override void Die()
    {
        base.Die();

        stateMachine.ChangeState(deadState);
    }

    protected override void SetupZeroKnockbackPower()
    {
        knockbackPower = new Vector2(0,0);
    }
}
