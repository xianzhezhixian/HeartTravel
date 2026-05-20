using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EntityFX))]
[RequireComponent(typeof(EnergyDrop))]
public class Enemy : Entity
{
    [SerializeField] protected LayerMask whatIsPlayer;
    
    [Header("被震慑信息")]
    public float stunDuration;
    public Vector2 stunDirection;
    protected bool canBeStunned;
    [SerializeField] protected GameObject counterImage;


    [Header("移动信息")]
    public float moveSpeed;
    public float idleTime;
    public float battleTime;
    private float defaultMoveSpeed;

    [Header("攻击信息")]
    public float agroDistance = 2;
    public float attackDistance;
    public float attackCooldown;
    public float minAttackCooldown;
    public float maxAttackCooldown;
    [HideInInspector] public float lastTimeAttacked;

    public float detectionRadius = 6f;  // 检测半径
    public EnemyStateMachine stateMachine { get; private set; }
    public string lastAnimBoolName {  get; private set; }

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new EnemyStateMachine();
        defaultMoveSpeed = moveSpeed;
    }

    protected override void  Update()
    {
        base.Update();

        stateMachine.currentState.Update();

    }
    //指定动画名称
    public virtual void AssignLastAnimName(string _animBoolName) => lastAnimBoolName = _animBoolName;

    // 减速
    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        moveSpeed = moveSpeed * (1 - _slowPercentage);
        anim.speed = anim.speed * (1 - _slowPercentage);

        Invoke("ReturnDefualtSpeed", _slowDuration);

    }

    protected override void ReturnDefualtSpeed()
    {
        base.ReturnDefualtSpeed();

        moveSpeed = defaultMoveSpeed;
    }

    public virtual void FreezeTime(bool _timeFrozen)
    {
        if(_timeFrozen)
        {
            moveSpeed = 0;
            anim.speed = 0;
        }
        else
        {
            moveSpeed = defaultMoveSpeed;
            anim.speed = 1;
        }
    }

    public virtual void FreezeTimeFor(float _duration) => StartCoroutine(FreezeTimeCoroutine(_duration));
 

    protected virtual IEnumerator FreezeTimeCoroutine(float _second)
    {
        FreezeTime(true);

        yield return new WaitForSeconds(_second);

        FreezeTime(false);
    }

    #region 反击攻击窗口
    public virtual void OpenCounterAttackWindow()
    {
        canBeStunned = true;
        counterImage.SetActive(true);
    }

    public virtual void CloseCounterAttackWindow()
    {
        canBeStunned = false;
        counterImage.SetActive(false);
    }
    #endregion
    public virtual bool CanBeStunned()
    {
        if(canBeStunned)
        {
            CloseCounterAttackWindow();
            return true;
        }
        return false;
    }
    public virtual void AnimationFinishTrigger() => stateMachine.currentState.AnimationFinishTrigger();

 

    //是否侦测到玩家 侦测圆
    public virtual bool IsPlayerDetected()
    {
        // 圆形检测，更符合直觉
        Collider2D playerCollider = Physics2D.OverlapCircle(
            transform.position,
            detectionRadius,
            whatIsPlayer
        );

        if (playerCollider == null) return false;

        // 检查是否有墙阻挡
        Vector2 directionToPlayer = playerCollider.transform.position - wallCheck.position;
        RaycastHit2D wallHit = Physics2D.Raycast(
            wallCheck.position,  // 使用 wallCheck 而不是 transform.position
            directionToPlayer.normalized,
            directionToPlayer.magnitude,
            whatIsGround
        );
        // 可视化调试
        Debug.DrawLine(wallCheck.position, playerCollider.transform.position,
                       wallHit.collider == null ? Color.green : Color.red, 0.1f);

        return wallHit.collider == null;  // 没有墙阻挡才返回 true
    }


    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + attackDistance * facingDir, transform.position.y));
    }
}
