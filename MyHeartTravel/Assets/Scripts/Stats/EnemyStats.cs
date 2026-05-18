using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStats : CharacterStats
{
    private Enemy enemy;
    private EnergyDrop energyDrop;
    public Stat soulsDropAmount;



    protected override void Start()
    {
        soulsDropAmount.SetDefaltValue(100);
        base.Start();
        enemy = GetComponent<Enemy>();
        energyDrop = GetComponent<EnergyDrop>();
    }



    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);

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
        PlayerManager.instance.currency += soulsDropAmount.GetValue();
        Destroy(gameObject, 5f);
    }

    public void OnHit()
    {
        if (energyDrop != null)
            energyDrop.DropEnergyOnHit();
    }

}
