using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStats : CharacterStats
{
    private Enemy enemy;
    private EnergyDrop energyDrop;

    [Header("生命值系统")]
    public int currentHealth;      //  当前生命值
    public Stat maxHealth;         //  最大生命值

    public System.Action<int, int> onEnemyHealthChanged;


    protected override void Start()
    {
       
        base.Start();
        currentHealth = GetMaxHealthValue();
        enemy = GetComponent<Enemy>();
        energyDrop = GetComponent<EnergyDrop>();
    }
    public int GetMaxHealthValue()
    {
        return maxHealth.GetValue();
    }


    public override void TakeDamage(int _damage, Transform _attacker = null)
    {
        if (isInvincible || isDead) return;


        currentHealth -= _damage;
        onEnemyHealthChanged?.Invoke(currentHealth, GetMaxHealthValue());

        //受击效果
        GetComponent<Entity>().DamageImpact();
        if (fx != null)
        {
            fx.StartCoroutine(fx.FlashFX());  // 闪白效果
        }

        if (currentHealth <= 0)
        {
            Die();
        }

        BossIdentifier boss = GetComponent<BossIdentifier>();
        if (boss != null)
        {
            OnHit();
        }

    }

    protected override void Die()
    {
        base.Die();
        enemy.Die();

        // 掉落能量（普通敌人）
        if (energyDrop != null)
            energyDrop.DropEnergyOnDeath();

        // 如果是 BOSS，解锁武器
        BossIdentifier boss = GetComponent<BossIdentifier>();
        if (boss != null)
        {
            WeaponGachaManger.instance?.UnlockWeaponByBoss(boss.bossId);
        }

        // 触发血量变化事件（通知BOSS死亡）
        onEnemyHealthChanged?.Invoke(0, GetMaxHealthValue());
        Destroy(gameObject, 5f);
    }

    public void OnHit()
    {
        if (energyDrop != null)
            energyDrop.DropEnergyOnHit();
    }

}
