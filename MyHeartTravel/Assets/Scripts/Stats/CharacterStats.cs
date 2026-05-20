using System.Collections;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public EntityFX fx;
    [Header("进攻统计信息")]
    public Stat damage;

    [SerializeField] private GameObject shockStrikePrefab;
    private int shockDamage;



    public bool isDead{ get; private set; }
    public bool isInvincible;
    private bool isVulnerable;



    protected virtual void Start()
    {
        fx = GetComponent<EntityFX>();

    }


    public void MakeVulnerableFor(float _duration)=>StartCoroutine(VulnerableCoroutine(_duration));

    private IEnumerator VulnerableCoroutine(float _duration)
    {
        isVulnerable = true;

        yield return new WaitForSeconds(_duration);

        isVulnerable = false;
    }


    public virtual void IncreaseStatBy(int _modifer,float _duration,Stat _statToModify)
    {
        StartCoroutine(StatModCoroutine(_modifer, _duration, _statToModify));
    }

    private IEnumerator StatModCoroutine(int _modifer, float _duration, Stat _statToModify)
    {
        _statToModify.AddModifier(_modifer);

        yield return new WaitForSeconds(_duration);

        _statToModify.RemoveModifier(_modifer);
    }
    //攻击伤害
    public virtual void DoDamage(CharacterStats _targetStats,Transform _attacker=null)
    {
        if (_targetStats.isInvincible) return;

        int totalDamage = damage.GetValue();
        _targetStats.TakeDamage(totalDamage);

        // 创建受击特效
        fx.CreateHitFx(_targetStats.transform, false);
    }


    
   
    
    //受伤害
    public virtual void TakeDamage(int _damage, Transform _attacker = null)
    {
      
    }


    protected virtual void Die()
    {
        isDead = true;
    }

    public void KillEntity()
    {
        if(!isDead)
            Die();
    }
    public void MakeInvincible(bool _invincible)=> isInvincible = _invincible;




    ////判断是否暴击
    //protected bool CanCrit()
    //{
    //    int totalCritcalChance = critChance.GetValue();
    //    if(Random.Range(0,100) <= totalCritcalChance )
    //    {
    //        return true;
    //    }
    //    return false;
    //}

    ////计算暴击伤害
    //protected int CalculateCriticalDamage(int _damage)
    //{
    //    float totalCritPower = (critPower.GetValue()) * .01f;
    //    float criticalDamage = _damage * totalCritPower;

    //    return Mathf.RoundToInt(criticalDamage);
    //}




    //这个之后作为武器的附加效果
    private void HitNearestTargetWithShockStrike()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 25);

        float closestDistance = Mathf.Infinity;
        Transform closestEnemy = null;

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null && Vector2.Distance(transform.position, hit.transform.position) > 1)
            {
                float distanceToEnemy = Vector2.Distance(transform.position, hit.transform.position);
                if (distanceToEnemy < closestDistance)
                {
                    closestDistance = distanceToEnemy;
                    closestEnemy = hit.transform;
                }
            }
            if (closestEnemy == null)
                closestEnemy = transform;

        }
        if (closestEnemy != null)
        {
            GameObject newShockStrike = Instantiate(shockStrikePrefab, transform.position, Quaternion.identity);
            newShockStrike.GetComponent<ShockStrike_Controller>().Setup(shockDamage, closestEnemy.GetComponent<CharacterStats>());
        }
    }

}
