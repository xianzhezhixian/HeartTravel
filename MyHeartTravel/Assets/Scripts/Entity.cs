using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    #region ���
    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public EntityFX fx { get; private set; }
    public SpriteRenderer sr { get; private set; }
    public CharacterStats stats { get; private set; }
    public CapsuleCollider2D cd { get; private set; }
    #endregion

    #region �������
    [Header("�������")]
    public Transform attackCheck;
    public float attackCheckRadius = 0.8f;
    #endregion

    #region ��ײ�������
    [Header("������")]
    public Transform groundCheck;
    public float groundCheckDistance = 0.25f;
    public Vector2 groundBoxSize = new Vector2(0.6f, 0.15f);

    [Header("ǽ����")]
    public Transform wallCheck;
    public float wallCheckDistance = 0.1f;
    public Vector2 wallBoxSize = new Vector2(0.05f, 1f);

    [Header("������")]
    public LayerMask whatIsGround;
    #endregion

    #region ����ϵͳ
    [Header("������Ϣ")]
    public Vector2 knockbackPower;
    public Vector2 knockbackOffset;
    public float knockbackDuration;
    protected bool isKnocked;
    #endregion

    #region ������״̬
    public int knockbackDir { get; private set; }
    public int facingDir { get; private set; } = 1;
    protected bool facingRight = true;
    public System.Action onFlipped;
    #endregion


    protected virtual void Awake()
    {

    }

    protected virtual void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        fx = GetComponent<EntityFX>();
        stats = GetComponent<CharacterStats>();
        cd = GetComponent<CapsuleCollider2D>();
    }

    protected virtual void Update()
    {

    }

    #region �ٶȿ���
    public void SetZeroVelocity()
    {
        if (isKnocked) return;
        rb.linearVelocity = Vector2.zero;
    }

    public void SetVelocity(float _xVelocity, float _yVelocity)
    {
        if (isKnocked) return;
        rb.linearVelocity = new Vector2(_xVelocity, _yVelocity);
        FlipController(_xVelocity);
    }

    public void SetVelocitySmooth(float targetX, float smoothTime = 10f)
    {
        if (isKnocked) return;
        float newX = Mathf.Lerp(rb.linearVelocity.x, targetX, smoothTime * Time.deltaTime);
        rb.linearVelocity = new Vector2(newX, rb.linearVelocity.y);
    }
    #endregion

    #region ��ײ���
    public virtual bool IsGroundedDetected()
    {
        if (groundCheck == null) return false;

        // Ĭ��ʵ�֣������ã�
        Vector2 boxCenter =
            groundCheck.position + Vector3.down * groundCheckDistance * 0.5f;

        RaycastHit2D hit = Physics2D.BoxCast(
            boxCenter,
            groundBoxSize,
            0f,
            Vector2.down,
            groundCheckDistance,
            whatIsGround
        );

        return hit.collider != null;
    }

    /// <summary>
    /// ʹ��BoxCast���ǽ�棬��ֹǽ�Ƕ���
    /// </summary>
    public virtual bool IsWallDetected()
    {
        if (wallCheck == null) return false;

        RaycastHit2D hit = Physics2D.BoxCast(
            wallCheck.position,
            wallBoxSize,
            0f,
            Vector2.right * facingDir,
            wallCheckDistance,
            whatIsGround
        );

        return hit.collider != null;
    }

    /// <summary>
    /// ����ȷ�ĵ����⣨������������
    /// </summary>
    public virtual bool IsGroundedPrecise()
    {
        if (cd == null) return false;

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(whatIsGround);
        filter.useTriggers = false;

        RaycastHit2D[] results = new RaycastHit2D[3];
        int count = cd.Cast(Vector2.down, filter, results, 0.05f);

        return count > 0;
    }
    #endregion

    #region ���ӻ�����
    protected virtual void OnDrawGizmos()
    {
        if (groundCheck == null || wallCheck == null) return;

        // ===== ������ =====
        Gizmos.color = Color.green;
        Vector3 boxCenter =
            groundCheck.position + Vector3.down * groundCheckDistance * 0.5f;
        Gizmos.DrawWireCube(boxCenter, new Vector3(groundBoxSize.x, groundBoxSize.y, 0));



        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(
            wallCheck.position + Vector3.right * facingDir * wallCheckDistance * 0.5f,
            new Vector3(wallBoxSize.x, wallBoxSize.y, 0)
        );

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(attackCheck.position, attackCheckRadius);
    }
    #endregion

    #region ��תϵͳ
    public virtual void Flip()
    {
        if (isKnocked) return;

        facingDir *= -1;
        facingRight = !facingRight;
        transform.Rotate(0f, 180f, 0f);

        onFlipped?.Invoke();
    }

    public virtual void FlipController(float _x)
    {
        if (_x > 0 && !facingRight)
            Flip();
        else if (_x < 0 && facingRight)
            Flip();
    }
    #endregion

    #region ����ϵͳ
    public virtual void DamageImpact() => StartCoroutine(HitKnockback());

    public virtual void SetupKnockbackDirection(Transform _damageDirection)
    {
        if (_damageDirection.position.x > transform.position.x)
            knockbackDir = -1;
        else
            knockbackDir = 1;
    }

    public void SetupKnockbackPower(Vector2 _knockbackPower) => knockbackPower = _knockbackPower;

    protected virtual IEnumerator HitKnockback()
    {
        isKnocked = true;

        float xOffset = Random.Range(knockbackOffset.x, knockbackOffset.y);
        Vector2 force = new Vector2(
            (knockbackPower.x + xOffset) * knockbackDir,
            knockbackPower.y
        );

        rb.linearVelocity = force;

        yield return new WaitForSeconds(knockbackDuration);

        isKnocked = false;
        SetupZeroKnockbackPower();
    }

    protected virtual void SetupZeroKnockbackPower()
    {
        knockbackPower = Vector2.zero;
    }
    #endregion

    #region �麯��
    public virtual void SlowEntityBy(float _slowPercentage, float _slowDuration) { }
    protected virtual void ReturnDefualtSpeed() { anim.speed = 1; }
    public virtual void Die() { }
    #endregion
}