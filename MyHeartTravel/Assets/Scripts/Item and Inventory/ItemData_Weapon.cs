using System.Collections.Generic;
using UnityEngine;

//public enum WeaponType 
//{
//    Weapon,//武器
//}


[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Weapon")]
public class ItemData_Weapon : ItemData
{
    //public WeaponType  equipmentType;
    [Header("特别效果")]
    public float itemCooldown;
    public ItemEffect[] itemEffects;

    [Header("武器属性")]
    public int damage;
    public int critChance;
    public int critPower;

    [Header("魔法数据")]
    public int fireDamage;
    public int iceDamage;
    public int lightningDamage;


    private int descriptionLength;

    //执行物品效果
    public void Effect(Transform _enemyPosition)
    {
        foreach(var item in itemEffects)
        {
            item.ExecuteEffect(_enemyPosition);
        }
    }

    // 应用武器属性到玩家
    public void ApplyWeaponStats(PlayerStats playerStats)
    {
        playerStats.damage.AddModifier(damage);
        playerStats.critChance.AddModifier(critChance);
        playerStats.critPower.AddModifier(critPower);

        playerStats.fireDamage.AddModifier(fireDamage);
        playerStats.iceDamage.AddModifier(iceDamage);
        playerStats.lightningDamage.AddModifier(lightningDamage);
    }

    // 移除武器属性
    public void RemoveWeaponStats(PlayerStats playerStats)
    {
        playerStats.damage.RemoveModifier(damage);
        playerStats.critChance.RemoveModifier(critChance);
        playerStats.critPower.RemoveModifier(critPower);

        playerStats.fireDamage.RemoveModifier(fireDamage);
        playerStats.iceDamage.RemoveModifier(iceDamage);
        playerStats.lightningDamage.RemoveModifier(lightningDamage);
    }

    //获取武器数值文本
    public override string GetDescription()
    {
        sb.Length = 0;
        descriptionLength = 0;

        AddItemDescription(damage,"Damage");
        AddItemDescription(critChance,"CritChance");
        AddItemDescription(critPower,"CritPower");


        AddItemDescription(fireDamage, "FireDamage");
        AddItemDescription(iceDamage, "IceDamage");
        AddItemDescription(lightningDamage, "lightningDam.");

        for (int i = 0; i < itemEffects.Length; i++)
        {
            if (itemEffects[i].effectDescription.Length >0)
            {
                sb.AppendLine();
                sb.AppendLine("Unique +" +itemEffects[i].effectDescription);
                descriptionLength++;
            }
        }


        //控制窗口大小
        if (descriptionLength < 5)
        {
            for (int i = 0; i < 5 - descriptionLength; i++)
            {
                sb.AppendLine();
                sb.Append("");
            }
        }



        return sb.ToString();
    }
    // 格式化武器数值文本
    private void AddItemDescription(int _value,string _name)
    {
        if(_value != 0)
        {
            if (sb.Length > 0)// 如果StringBuilder对象sb中已经有内容
                sb.AppendLine();// 在sb的末尾添加一个换行符，以便新内容从新的一行开始

            if (_value > 0)
                sb.Append("+ " + _value + " " + _name);// 将_name和_value格式化为"name: value"的形式，并添加到sb中

            descriptionLength++;
        }
    }
}
