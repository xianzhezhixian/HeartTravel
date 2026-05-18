using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class Inventory : MonoBehaviour,ISaveManager
{
    public static Inventory instance;

    public List<ItemData> startingItems;


    public List<InventoryItem> stash;
    public Dictionary<ItemData, InventoryItem> stashDictionary;


    [Header("库存UI")]
    [SerializeField] private Transform stashSlotParent;

    private UI_ItemSlot[] stashItemSlot;



    [Header("数据库")]
    public List<ItemData> itemDataBase;
    public List<InventoryItem> loadedItems;
    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }
    private void Start()
    {

        stash = new List<InventoryItem>();
        stashDictionary = new Dictionary<ItemData, InventoryItem>();

        stashItemSlot = stashSlotParent.GetComponentsInChildren<UI_ItemSlot>(); 

    }

    private void AddStartingItems()
    {
        // 只处理任务道具（花瓣）
        if (loadedItems.Count > 0)
        {
            foreach (InventoryItem item in loadedItems)
            {
                // 确保只加载任务道具
                if (item.data.itemType == ItemType.QuestItem)
                {
                    for (int i = 0; i < item.stackSize; i++)
                    {
                        AddItem(item.data);
                    }
                }
            }
            return;
        }
        // 起始物品也应该是任务道具
        for (int i = 0; i < startingItems.Count; i++)
        {
            if (startingItems[i] != null && startingItems[i].itemType == ItemType.QuestItem)
                AddItem(startingItems[i]);
        }
    }

    //更新插槽UI
    private void UpdateSlotUI()
    {
        for (int i = 0; i < stashItemSlot.Length; i++)
        {
            stashItemSlot[i].CleanUpSlot();
        }
        for (int i = 0; i < stash.Count; i++)
        {
            stashItemSlot[i].UpdateSlot(stash[i]);
        }
    }


    //添加物品到库存
    public void AddItem(ItemData _item)
    {
       if(_item.itemType == ItemType.QuestItem)
        {
            AddToStash(_item);
            //检查任务道具解锁武器
            WeaponGachaManger.instance?.CheckQuestItemUnlocks();
        }
        UpdateSlotUI();
    }

    private void AddToStash(ItemData _item)
    {
        if (stashDictionary.TryGetValue(_item, out InventoryItem value))
        {
            value.AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(_item);
            stash.Add(newItem);
            stashDictionary.Add(_item, newItem);
        }
    }

    //移除物品
    public void RemoveItem(ItemData _item)
    {
        // 只处理任务道具
        if (stashDictionary.TryGetValue(_item, out InventoryItem stashValue))
        {
            if (stashValue.stackSize <= 1)
            {
                stash.Remove(stashValue);
                stashDictionary.Remove(_item);
            }
            else
                stashValue.RemoveStack();
        }
        UpdateSlotUI();
    }

    public List<InventoryItem> GetStashList() => stash;



    public void LoadData(GameData _data)
    {
        foreach(KeyValuePair<string,int>pair in _data.inventory)
        {
            foreach(var item in itemDataBase)
            {
                if(item != null && item.itemId == pair.Key)
                {
                    InventoryItem itemToLoad = new InventoryItem(item);
                    itemToLoad.stackSize = pair.Value;

                    loadedItems.Add(itemToLoad);
                }
            }
        }

        AddStartingItems();
    }

    public void SaveData(ref GameData _data)
    {
        _data.inventory.Clear();
        _data.equipmentId.Clear();

        foreach(KeyValuePair<ItemData,InventoryItem> pair in stashDictionary)
        {
            _data.inventory.Add(pair.Key.itemId, pair.Value.stackSize);
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Fill up item data base")]
    private void FillupItemDataBase() => itemDataBase = new List<ItemData>(GetItemsDatabase());

    private List<ItemData> GetItemsDatabase()
    {
        List<ItemData> itemDataBase = new List<ItemData>();
        string[] assetNames = AssetDatabase.FindAssets("t:ItemData", new[] { "Assets/Data/Items" });
        
        foreach(string SOName in assetNames)
        {
            var SOpath = AssetDatabase.GUIDToAssetPath(SOName);
            var itemData = AssetDatabase.LoadAssetAtPath<ItemData>(SOpath);
            itemDataBase.Add(itemData);
        }

        return itemDataBase;
    }
#endif
}
