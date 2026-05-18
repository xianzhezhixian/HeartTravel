using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemDrop : EnergyDrop
{
    //[Header("玩家物品掉落")]
    //[SerializeField] private float chanceToLooseItems;
    //[SerializeField] private float chanceToLooseMaterials;

    //public override void GenerateDrop()
    //{
    //    Inventory inventory =Inventory.instance;
    //    List<InventoryItem> itemsToUnequip = new List<InventoryItem>();
    //    List<InventoryItem> materialsToLoose = new List<InventoryItem>();
    //    //循环列表，随机掉落物品
    //    foreach(InventoryItem item in inventory.GetEquipmentList())
    //    {
    //        if(Random.Range(0,100) <= chanceToLooseItems)
    //        {
    //            DropItem(item.data);
    //            itemsToUnequip.Add(item);
    //        }
    //    }
    //    for (int i = 0; i < itemsToUnequip.Count; i++)
    //    {
    //        inventory.UnequipItem(itemsToUnequip[i].data as ItemData_Equipment);
    //    }

    //    foreach(InventoryItem item in inventory.GetStashList())
    //    {
    //        if(Random.Range(0,100) <= chanceToLooseMaterials)
    //        {
    //            DropItem(item.data);
    //            materialsToLoose.Add(item);
    //        }
    //    }

    //    for (int i = 0; i < materialsToLoose.Count; i++)
    //    {
    //        inventory.RemoveItem(materialsToLoose[i].data);
    //    }
    //}
}
