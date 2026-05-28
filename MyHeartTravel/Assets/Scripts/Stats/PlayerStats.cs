using System.Collections;
using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class PlayerStats : CharacterStats
{
    private Player player;

    [Header("瞄准点设置")]
    public GameObject dotPrefab; // 拖入您的点预制体
    public Transform dotsParent; // 拖入一个空的父物体
    private GameObject[] dots;
    private int numberOfDots = 20; // 默认点数，后续可从武器读取


    [Header("默认武器")]
    public ItemData_Weapon defaultWeapon; // 默认武器
    
    [Header("心数系统")]
    public HeartSystem hearts = new HeartSystem();

    // 当前装备的武器
    public ItemData_Weapon currentWeapon;

    private bool isUsingWeapon = false;


    public System.Action<int, int> onPlayerHeartsChanged;
    // 武器计时器相关
    private Coroutine weaponTimerCoroutine;
    private float weaponDuration = 10f; // 武器持续时间
    private float weaponStartTime; //记录武器开始时间

    protected override void Start()
    {
        base.Start();
        player = GetComponent<Player>();

        // 初始化心数
        hearts.ResetToFull();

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

    // 检查当前是否装备了剑类武器（包含 SwordEffect）
    public bool HasSwordWeaponEquipped()
    {
        if (currentWeapon == null)
            return false;

        // 检查当前武器是否有 SwordEffect
        foreach (ItemEffect effect in currentWeapon.itemEffects)
        {
            if (effect is SwordEffect)
                return true;
        }
        return false;
    }

    // 使用当前武器
    public void UseActiveWeapon()
    {

        if (currentWeapon != null)
        {
            currentWeapon.ExecuteActiveEffects(transform);
        }
    }

    public void TriggerPassiveWeaponEffects(Transform enemyTransform)
    {
        if (currentWeapon != null)
        {
            currentWeapon.ExecutePassiveEffects(enemyTransform);
        }
    }


    // 装备默认武器
    private void EquipDefaultWeapon()
    {
        if (defaultWeapon == null)
        {
            return;
        }

        currentWeapon = defaultWeapon;
        defaultWeapon.ApplyWeaponStats(this);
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


    // 重写 TakeDamage 方法
    public override void TakeDamage(int _damage, Transform _attacker = null)
    {
        // 玩家不受数值伤害，只扣心
        TakeHeartDamage(_attacker);
    }

    // 玩家专用：扣心
    public void TakeHeartDamage(Transform _attacker)
    {
        if (isInvincible || isDead) return;
        bool survived = hearts.LoseHeart();
        onPlayerHeartsChanged?.Invoke(hearts.currentHearts, hearts.maxHearts);

        if (fx != null)
        {
            fx.StartCoroutine(fx.FlashFX());  // 闪白效果
        }

        if (player != null)
        {
            player.SetupKnockbackDirection(_attacker);
            // 击退效果
            // 触发击退效果
            player.DamageImpact();
        }

        AudioManager.instance.PlaySFX(19);
        // 受击效果
        if (fx != null)
        {;
            fx.StartCoroutine(fx.FlashFX());  // 闪白效果
        }

        // 无敌时间
        if (player != null)
        {
            StartCoroutine(InvincibleTimer());
        }


        if (!survived)
        {
            Die();
        }
    }

    // 无敌时间协程
    private IEnumerator InvincibleTimer()
    {
        isInvincible = true;
        yield return new WaitForSeconds(1f); // 无敌1秒
        isInvincible = false;
    }
    // 玩家专用：加心
    public void HealHeart()
    {
        hearts.GainHeart();
        onPlayerHeartsChanged?.Invoke(hearts.currentHearts, hearts.maxHearts);
    }

    // 增加最大心数
    public void AddMaxHeart()
    {
        hearts.AddMaxHeart();
        onPlayerHeartsChanged?.Invoke(hearts.currentHearts, hearts.maxHearts);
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


    public void CloneDoDamage(CharacterStats _targetStats,float _multiplier)
    {

        int totalDamage = damage.GetValue();

        if(_multiplier>0)
            totalDamage = Mathf.RoundToInt(totalDamage*_multiplier);

        _targetStats.TakeDamage(totalDamage);

    }

    // 初始化点数组
    public void InitAimDots()
    {
        if (dotsParent == null) dotsParent = new GameObject("AimDots").transform;

        dots = new GameObject[numberOfDots];
        for (int i = 0; i < numberOfDots; i++)
        {
            dots[i] = Instantiate(dotPrefab, player.transform.position, Quaternion.identity, dotsParent);
            dots[i].SetActive(false);
        }
    }

    // 核心方法：更新瞄准点位置
    public void UpdateAimDots(ISwordAimHandler handler, Vector2 startPos, Vector2 direction, float force)
    {
        if (dots == null) InitAimDots(); // 安全检查

        for (int i = 0; i < dots.Length; i++)
        {
            if (handler != null)
            {
                // 使用 Effect 提供的逻辑计算位置
                dots[i].transform.position = handler.GetDotPosition(i, startPos, direction, force);
            }
            else
            {
                // 默认逻辑
                dots[i].transform.position = startPos + (Vector2)direction * (i * 0.2f);
            }

            dots[i].SetActive(true);
        }
    }

    // 隐藏点
    public void HideAimDots()
    {
        if (dots == null) return;
        foreach (var dot in dots)
        {
            if (dot != null) dot.SetActive(false);
        }
    }
}
