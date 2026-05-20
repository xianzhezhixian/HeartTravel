using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject : MonoBehaviour
{
    [SerializeField] private ItemData itemData;


    private void Start()
    {
        StartCoroutine(CheckQuestItem());
    }

    private IEnumerator CheckQuestItem()
    {
        // 等两帧，确保 Inventory 和 GameData 全部加载完成
        yield return null;
        yield return null;

        if (itemData == null) yield break;
        if (itemData.itemType != ItemType.QuestItem) yield break;
        if (string.IsNullOrEmpty(itemData.itemId)) yield break;

        if (SaveManager.instance == null || SaveManager.instance.gameData == null)
            yield break;

        // 关键判断：本存档是否已经拿过
        if (SaveManager.instance.gameData.acquiredQuestItemIds.Contains(itemData.itemId))
        {
            Destroy(gameObject);
        }
    }
    private void OnValidate()
    {
        SetupVisuals();
    }


    private void SetupVisuals()
    {
        if (itemData == null)
            return;

        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.sprite = itemData.itemIcon;
        gameObject.name = "Item - " + itemData.itemName;
    }

 

    public void PickupItem()
    {
        if (itemData == null)
            return;

        if (itemData.itemType == ItemType.QuestItem)
        {
            // 记录到当前存档
            if (SaveManager.instance != null && SaveManager.instance.gameData != null)
            {
                if (!SaveManager.instance.gameData.acquiredQuestItemIds.Contains(itemData.itemId))
                {
                    SaveManager.instance.gameData.acquiredQuestItemIds.Add(itemData.itemId);
                    SaveManager.instance.SaveGame();
                }
            }

            AudioManager.instance.PlaySFX(11, transform);
            Inventory.instance.AddItem(itemData);
            Destroy(gameObject);
        }
    }


}
