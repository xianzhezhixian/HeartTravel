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

        // 【关键修改】在 Awake 里就强制初始化数据库和物品
        InitializeInventory();
    }

    private void Start()
    {

        stash = new List<InventoryItem>();
        stashDictionary = new Dictionary<ItemData, InventoryItem>();

        stashItemSlot = stashSlotParent.GetComponentsInChildren<UI_ItemSlot>();
        AddStartingItems();
        // 初始化UI
        UpdateSlotUI();
    }


    // 公共方法，用于从外部加载数据后刷新库存
    public void InitializeInventory()
    {
        // 1. 确保列表已创建
        if (stash == null) stash = new List<InventoryItem>();
        if (stashDictionary == null) stashDictionary = new Dictionary<ItemData, InventoryItem>();

        // 2. 强制填充数据库
        // 这一步会立刻执行 FillupItemDataBase 的逻辑
        FillupItemDataBase();

        // 3. 确保 UI 槽位已获取
        if (stashSlotParent != null)
        {
            stashItemSlot = stashSlotParent.GetComponentsInChildren<UI_ItemSlot>();
        }
    }


    private void AddStartingItems()
    {
        // 如果有存档数据，加载存档中的所有物品
        if (loadedItems.Count > 0)
        {
            foreach (InventoryItem item in loadedItems)
            {
                if (item.data != null)
                {
                    // 为了效率，直接把存档里的数量设置给 stash 字典
                    if (stashDictionary.TryGetValue(item.data, out InventoryItem existingItem))
                    {
                        existingItem.stackSize = item.stackSize;
                    }
                    else
                    {
                        InventoryItem newItem = new InventoryItem(item.data)
                        {
                            stackSize = item.stackSize
                        };
                        stash.Add(newItem);
                        stashDictionary.Add(item.data, newItem);
                    }
                }
            }


            // 更新 UI
            UpdateSlotUI();
            return;
        }

        // 如果没有存档（新游戏），给予初始物品
        for (int i = 0; i < startingItems.Count; i++)
        {
            if (startingItems[i] != null)
            {
                AddItem(startingItems[i]);
            }
        }
    }

    //更新插槽UI
    private void UpdateSlotUI()
    {
        if (stashItemSlot == null) return;

        for (int i = 0; i < stashItemSlot.Length; i++)
        {
            if (stashItemSlot[i] != null)
                stashItemSlot[i].CleanUpSlot();
        }

        for (int i = 0; i < stash.Count; i++)
        {
            if (i < stashItemSlot.Length && stashItemSlot[i] != null)
            {
                stashItemSlot[i].UpdateSlot(stash[i]);
            }
        }
    }


    //添加物品到库存
    public void AddItem(ItemData _item)
    {
        if (_item == null) return;

        if (_item.itemType == ItemType.QuestItem)
        {
            AddToStash(_item);
            //检查任务道具解锁武器
            WeaponGachaManger.instance?.CheckQuestItemUnlocks();
        }
        UpdateSlotUI();
    }

    private void AddToStash(ItemData _item)
    {
        Debug.Log($"Adding item to stash: {_item.itemName}");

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
        loadedItems.Clear();

        if (_data.inventory == null) return;

        foreach (KeyValuePair<string,int>pair in _data.inventory)
        {
            foreach (var item in itemDataBase)
            {
                if(item != null && item.itemId == pair.Key)
                {
                    InventoryItem itemToLoad = new InventoryItem(item);
                    itemToLoad.stackSize = pair.Value;
                    loadedItems.Add(itemToLoad);
                    break;
                }
            }
        }



        AddStartingItems();
    }

    public void SaveData(GameData _data)
    {
        
        _data.inventory.Clear();
        _data.equipmentId.Clear();

        foreach (KeyValuePair<ItemData, InventoryItem> pair in stashDictionary)
        {
            if (pair.Key != null && pair.Value != null)
            {
                _data.inventory.Add(pair.Key.itemId, pair.Value.stackSize);
            }
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Fill up item data base")]
    private void FillupItemDataBase() => itemDataBase = new List<ItemData>(GetItemsDatabase());

    private List<ItemData> GetItemsDatabase()
    {
        List<ItemData> itemDataBase = new List<ItemData>();
        string[] assetNames = AssetDatabase.FindAssets("t:ItemData", new[] { "Assets/Resources/QuestItems" });
        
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
