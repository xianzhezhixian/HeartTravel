using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private ItemData itemData;
    // OnValidate()用于在编辑器中自动更新游戏对象的图标和名称

    private void SetupVisuals()
    {
        if (itemData == null)
            return;

        GetComponent<SpriteRenderer>().sprite = itemData.itemIcon;
        gameObject.name = "Item object -" + itemData.name;
    }


    //设置物品信息，设置物品的速度，设置物品的图标和名称
    public void SetupItem(ItemData _itemData,Vector2 _velocity)
    {
        itemData = _itemData;
        rb.velocity = _velocity;

        SetupVisuals();
    }
    //捡起物品
    public void PickupItem()
    {
        if (!Inventory.instance.CanAddItem() && itemData.itemType == ItemType.Equipment)
        {
            rb.velocity = new Vector2(0,7);
            PlayerManager.instance.player.fx.CreatePopUpText("You can't carry any more items");
            return;
        }
        AudioManager.instance.PlaySFX(11,transform);
        Inventory.instance.AddItem(itemData);
        Destroy(gameObject);
    }
}
