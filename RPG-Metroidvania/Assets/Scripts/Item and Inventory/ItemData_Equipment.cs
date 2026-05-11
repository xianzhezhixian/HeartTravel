using System.Collections.Generic;
using UnityEngine;

public enum EquipmentType
{
    Weapon,//武器
    Armor,//护甲
    Amulet,//护符
    Flask //药水
}


[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Equipment")]
public class ItemData_Equipment : ItemData
{
    public EquipmentType equipmentType;
    [Header("特别效果")]
    public float itemCooldown;
    public ItemEffect[] itemEffects;

    [Header("主要数据")]
    public int strength;//力量
    public int agility;//敏捷
    public int intelligence;//智力
    public int vitality;//体力

    [Header("攻击数据")]
    public int damage;
    public int critChance;
    public int critPower;

    [Header("防御数据")]
    public int health;
    public int armor;
    public int evasion;
    public int magicResistance;

    [Header("魔法数据")]
    public int fireDamage;
    public int iceDamage;
    public int lightningDamage;

    [Header("制作要求")]
    public List<InventoryItem> craftingMaterials;

    private int descriptionLength;

    //执行物品效果
    public void Effect(Transform _enemyPosition)
    {
        foreach(var item in itemEffects)
        {
            item.ExecuteEffect(_enemyPosition);
        }
    }
    public void AddModifier()
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.strength.AddModifier(strength);
        playerStats.agility.AddModifier(agility);
        playerStats.intelligence.AddModifier(intelligence);
        playerStats.vitality.AddModifier(vitality);

        playerStats.damage.AddModifier(damage);
        playerStats.critChance.AddModifier(critChance);
        playerStats.critPower.AddModifier(critPower);

        playerStats.maxHealth.AddModifier(health);
        playerStats.armor.AddModifier(armor);
        playerStats.evasion.AddModifier(evasion);
        playerStats.magicResistance.AddModifier(magicResistance);

        playerStats.fireDamage.AddModifier(fireDamage);
        playerStats.iceDamage.AddModifier(iceDamage);
        playerStats.lightningDamage.AddModifier(lightningDamage);
    }

    public void RemoveModifier() 
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.strength.RemoveModifier(strength);
        playerStats.agility.RemoveModifier(agility);
        playerStats.intelligence.RemoveModifier(intelligence);
        playerStats.vitality.RemoveModifier(vitality);

        playerStats.damage.RemoveModifier(damage);
        playerStats.critChance.RemoveModifier(critChance);
        playerStats.critPower.RemoveModifier(critPower);

        playerStats.maxHealth.RemoveModifier(health);
        playerStats.armor.RemoveModifier(armor);
        playerStats.evasion.RemoveModifier(evasion);
        playerStats.magicResistance.RemoveModifier(magicResistance);

        playerStats.fireDamage.RemoveModifier(fireDamage);
        playerStats.iceDamage.RemoveModifier(iceDamage);
        playerStats.lightningDamage.RemoveModifier(lightningDamage);


    }

    public override string GetDescription()
    {
        sb.Length = 0;
        descriptionLength = 0;

        AddItemDescription(strength,"Strength");
        AddItemDescription(agility, "Agility");
        AddItemDescription(intelligence,"Intelligence");
        AddItemDescription(vitality,"Vitality");

        AddItemDescription(damage,"Damage");
        AddItemDescription(critChance,"CritChance");
        AddItemDescription(critPower,"CritPower");

        AddItemDescription(health, "Health");
        AddItemDescription(evasion, "Evasion");
        AddItemDescription(armor,"Armor");
        AddItemDescription(magicResistance, "MagicResist.");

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
