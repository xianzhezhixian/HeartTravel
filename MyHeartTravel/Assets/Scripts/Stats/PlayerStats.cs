using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class PlayerStats : CharacterStats
{
    private Player player;
    private int lastMaxHealth; // 记录上一次的最大生命值

    [Header("默认武器")]
    public ItemData_Weapon defaultWeapon; // 默认武器

    // 当前装备的武器
    public ItemData_Weapon currentWeapon;

    // 武器计时器相关
    private Coroutine weaponTimerCoroutine;
    private float weaponDuration = 10f; // 武器持续时间
    private float weaponStartTime; //记录武器开始时间

    protected override void Start()
    {
        base.Start();
        player = GetComponent<Player>();
        // 初始化 lastMaxHealth
        lastMaxHealth = GetMaxHealthValue();
        maxHealth.onValueChanged += OnMaxHealthChanged;

        // 装备默认武器
        EquipDefaultWeapon();
    }

    //获取当前武器剩余时间
    public float GetCurrentWeaponRemainingTime()
    {
        if (currentWeapon == null || currentWeapon == defaultWeapon)
            return 0;

        float elapsed = Time.time - weaponStartTime;
        return Mathf.Clamp(weaponDuration - elapsed, 0, weaponDuration);
    }


    // 装备默认武器
    private void EquipDefaultWeapon()
    {
        if (defaultWeapon == null)
        {
            Debug.LogWarning("默认武器未设置！");
            return;
        }

        currentWeapon = defaultWeapon;
        defaultWeapon.ApplyWeaponStats(this);
        Debug.Log($"装备默认武器：{defaultWeapon.itemName}");
    }

    // 装备武器并开始计时
    public void EquipWeaponWithTimer(ItemData_Weapon weapon)
    {
        // 如果已有武器，先移除旧武器属性
        if (currentWeapon != null)
        {
            currentWeapon.RemoveWeaponStats(this);
        }

        // 装备新武器
        currentWeapon = weapon;
        weapon.ApplyWeaponStats(this);
        weaponStartTime = Time.time;

        // 停止之前的计时器（如果有）
        if (weaponTimerCoroutine != null)
            StopCoroutine(weaponTimerCoroutine);

        // 开始新的计时器
        weaponTimerCoroutine = StartCoroutine(WeaponTimer());
    }

    private IEnumerator WeaponTimer()
    {
        yield return new WaitForSeconds(weaponDuration);

        // 时间到，切换回默认武器
        if (currentWeapon != null)
        {
            currentWeapon.RemoveWeaponStats(this);
            currentWeapon = null;

            // 装备默认武器
            EquipDefaultWeapon();
        }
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

        //玩家死亡时能量归零
        EnergyManager.instance?.ResetEnergy();

        GameManager.instance.lostCurrencyAmount = PlayerManager.instance.currency;
        PlayerManager.instance.currency = 0;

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

    }

    public override void OnEvasion()
    {
        player.skill.dodge.CreateMirageOnDodge();

    }

    public void CloneDoDamage(CharacterStats _targetStats,float _multiplier)
    {
        if (TargetcanAvoidAttack(_targetStats))
            return;

        int totalDamage = damage.GetValue();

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
