using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Weapon")]
public class ItemData_Weapon : ItemData
{
    //public WeaponType  equipmentType;
    [Header("特别效果")]
    public float itemCooldown;
    public ItemEffect[] itemEffects;

    [Header("武器属性")]
    public int damage;

    private int descriptionLength;

    //执行物品效果
    public void ExecuteActiveEffects(Transform _playerTransform)
    {
        foreach(var item in itemEffects)
        {
            item.ExecuteActiveEffect(_playerTransform);
        }
    }

    public void ExecutePassiveEffects(Transform enemyTransform)
    {
        foreach (var item in itemEffects)
        {
            item.ExecutePassiveEffect(enemyTransform);
        }
    }

    // 应用武器属性到玩家
    public void ApplyWeaponStats(PlayerStats playerStats)
    {
        playerStats.damage.AddModifier(damage);
    }

    // 移除武器属性
    public void RemoveWeaponStats(PlayerStats playerStats)
    {
        playerStats.damage.RemoveModifier(damage);
    }

}
