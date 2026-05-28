using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour, ISaveManager
{
    public static Inventory instance;

    public List<ItemData> startingItems;
    public List<InventoryItem> stash = new List<InventoryItem>();
    public Dictionary<ItemData, InventoryItem> stashDictionary =
        new Dictionary<ItemData, InventoryItem>();

    [Header("库存UI")]
    [SerializeField] private Transform stashSlotParent;
    private UI_ItemSlot[] stashItemSlots;

    private bool isDataLoaded = false;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        InitUISlots();
    }

    private void InitUISlots()
    {
        if (stashSlotParent == null)
        {
            Debug.LogError("stashSlotParent 未赋值！");
            return;
        }

        stashItemSlots = stashSlotParent.GetComponentsInChildren<UI_ItemSlot>(true);
        Debug.Log($" 初始化 UI 槽位数量: {stashItemSlots.Length}");
    }

    public List<InventoryItem> GetStashList() => stash;

    public void AddItem(ItemData item)
    {
        Debug.Log($"[Inventory] AddItem 开始 | 物品={item?.itemName} | 实例ID={GetInstanceID()}");
        if (item == null) return;

        if (item.itemType == ItemType.QuestItem)
        {
            AddToStash(item);
            WeaponGachaManger.instance?.CheckQuestItemUnlocks();
            SaveManager.instance?.SaveGame();
        }
        Debug.Log($"[Inventory] AddItem 完成 | stash数={stash.Count} | 实例ID={GetInstanceID()}");
        RefreshUI();
    }

    private void AddToStash(ItemData item)
    {
        if (stashDictionary.TryGetValue(item, out var invItem))
        {
            invItem.AddStack();
        }
        else
        {
            var newItem = new InventoryItem(item);
            stash.Add(newItem);
            stashDictionary.Add(item, newItem);
        }
    }

    public void RemoveItem(ItemData item)
    {
        if (stashDictionary.TryGetValue(item, out var invItem))
        {
            if (invItem.stackSize <= 1)
            {
                stash.Remove(invItem);
                stashDictionary.Remove(item);
            }
            else
            {
                invItem.RemoveStack();
            }
        }

        RefreshUI();
    }

    public void RefreshUI()
    {
        Debug.Log($"[Inventory] RefreshUI: slot数={stashItemSlots?.Length ?? 0}, stash物品数={stash.Count}");

        if (stashItemSlots == null || stashItemSlots.Length == 0)
        {
            InitUISlots();
        }

        for (int i = 0; i < stashItemSlots.Length; i++)
        {
            if (i < stash.Count)
                stashItemSlots[i].UpdateSlot(stash[i]);
            else
                stashItemSlots[i].CleanUpSlot();
        }
    }

    public void LoadData(GameData data)
    {
        stash.Clear();
        stashDictionary.Clear();


        if (data?.inventory == null || data.inventory.Count == 0)
        {
            isDataLoaded = true;
            return;
        }

        foreach (var pair in data.inventory)
        {
            var path = $"QuestItems/{pair.Key}";
            var itemData = Resources.Load<ItemData>($"QuestItems/{pair.Key}");

            if (itemData == null)
            {
                continue;
            }
            var item = new InventoryItem(itemData) { stackSize = pair.Value };
            stash.Add(item);
            stashDictionary[itemData] = item;
        }

        isDataLoaded = true;
        StartCoroutine(DelayedRefresh());
    }



    private IEnumerator DelayedRefresh()
    {
        yield return null;
        RefreshUI();
    }

    public void SaveData(GameData data)
    {
        if (data.inventory == null)
        {
            return;
        }

        data.inventory.Clear();

        foreach (var item in stash)
        {
            if (item.data != null)
            {
                data.inventory[item.data.itemName] = item.stackSize;
            }
        }

    }

}