using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private ItemData itemData;

    private void SetupVisuals()
    {
        if (itemData == null)
            return;

        GetComponent<SpriteRenderer>().sprite = itemData.itemIcon;
        gameObject.name = "Item - " + itemData.itemName;
    }

    // ��ʼ����Ʒ
    public void SetupItem(ItemData _itemData, Vector2 _velocity)
    {
        itemData = _itemData;
        rb.linearVelocity = _velocity;
        SetupVisuals();
    }

    // ������Զ��������ߣ�
    public void PickupItem()
    {
        if (itemData == null)
            return;

        if (itemData.itemType == ItemType.QuestItem)
        {
            AudioManager.instance.PlaySFX(11, transform);
            Inventory.instance.AddItem(itemData);
            Destroy(gameObject);
        }
    }
}
