using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class PlayerStats : CharacterStats
{
    private Player player;
    private int lastMaxHealth; // 记录上一次的最大生命值
    protected override void Start()
    {
        base.Start();
        player = GetComponent<Player>();
        // 初始化 lastMaxHealth
        lastMaxHealth = GetMaxHealthValue();
        maxHealth.onValueChanged += OnMaxHealthChanged;
    }

    private void OnMaxHealthChanged(int oldValue, int newValue)
    {
        // 按比例调整当前生命值
        AdjustCurrentHealthProportionally(oldValue, newValue);

        // 更新 lastMaxHealth
        lastMaxHealth = newValue;
    }

    private void AdjustCurrentHealthProportionally(int oldMax, int newMax)
    {
        if (oldMax <= 0)
        {
            currentHealth = newMax;
            return;
        }

        //  保存当前的生命值
        int oldCurrentHealth = currentHealth;

        //  计算比例
        float healthPercentage = (float)oldCurrentHealth / oldMax;

        //  计算新的生命值（不限制）
        int newCurrentHealth = Mathf.RoundToInt(newMax * healthPercentage);

        //  更新当前生命值
        currentHealth = newCurrentHealth;

        //  触发 UI 更新
        if (onHealthChanged != null)
        {
            onHealthChanged();
        }
    }

    public void UpdateMaxHealth()
    {
        int newMaxHealth = GetMaxHealthValue();
       
        // 如果当前生命值超过新的最大值，则调整为最大值
        if (currentHealth > newMaxHealth)
        {
            currentHealth = newMaxHealth;
        }

        // 触发 UI 更新
        if (onHealthChanged != null)
            onHealthChanged();
    }
    private void OnDestroy()
    {
        // 取消订阅，避免内存泄漏
        maxHealth.onValueChanged -= OnMaxHealthChanged;
    }

    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);
    }

    protected override void Die()
    {
        base.Die();
        player.Die();

        GameManager.instance.lostCurrencyAmount = PlayerManager.instance.currency;
        PlayerManager.instance.currency = 0;

        GetComponent<PlayerItemDrop>()?.GenerateDrop();
    }

    protected override void DecreaseHealthBy(int _damage)
    {
        base.DecreaseHealthBy(_damage);

        if(isDead)
            return;

        if(_damage > GetMaxHealthValue() * .3f)
        {
            player.SetupKnockbackPower(new Vector2(10,6));
            player.fx.ScreenShake(player.fx.shakeHighDamage);
            
            AudioManager.instance.PlaySFX(19);
        }

        ItemData_Equipment currentArmor = Inventory.instance.GetEquipment(EquipmentType.Armor);

        if (currentArmor != null)
            currentArmor.Effect(player.transform);
    }

    public override void OnEvasion()
    {
        player.skill.dodge.CreateMirageOnDodge();

    }

    public void CloneDoDamage(CharacterStats _targetStats,float _multiplier)
    {
        if (TargetcanAvoidAttack(_targetStats))
            return;

        int totalDamage = damage.GetValue() + strength.GetValue();

        if(_multiplier>0)
            totalDamage = Mathf.RoundToInt(totalDamage*_multiplier);

        if (CanCrit())
        {
            totalDamage = CalculateCriticalDamage(totalDamage);
        }

        totalDamage = CheckTargetArmor(_targetStats, totalDamage);
        _targetStats.TakeDamage(totalDamage);

        DoMagicalDamage(_targetStats);
    }


}
