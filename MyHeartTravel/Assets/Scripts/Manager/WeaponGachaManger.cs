using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponGachaManger : MonoBehaviour,ISaveManager
{
    public static WeaponGachaManger instance;


    [Header("抽取设置")]
    public int gachaCost = 50;

    [Header("武器池")]
    public List<ItemData_Weapon> unlockedWeapons = new List<ItemData_Weapon>();

    [Header("BOSS解锁武器")]
    public List<BossWeaponMapping> bossUnlocks = new List<BossWeaponMapping>();

    [Header("任务道具解锁武器")]
    public List<QuestItemWeaponMapping> questItemUnlocks = new List<QuestItemWeaponMapping>();

    // 武器解锁事件
    public System.Action onWeaponUnlocked;

    private bool isGachaing = false;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);


    }

    //BOSS 死亡时调用（解锁武器）
    public void UnlockWeaponByBoss(string bossId)
    {
        foreach (var mapping in bossUnlocks)
        {
            if (mapping.bossId == bossId)
            {
                if (!unlockedWeapons.Contains(mapping.weapon))
                {
                    unlockedWeapons.Add(mapping.weapon);
                    Debug.Log($"BOSS {bossId} 解锁武器：{mapping.weapon.itemName}");

                    // 显示解锁提示（单独处理）
                    ShowUnlockNotification(mapping.weapon);

                    // 触发通用事件更新UI
                    onWeaponUnlocked?.Invoke();
                }
                break;
            }
        }
    }

    // 在 CheckQuestItemUnlocks 方法中
    public void CheckQuestItemUnlocks()
    {
        if (Inventory.instance == null)
            return;

        // 使用 GetStashList() 方法
        List<InventoryItem> stash = Inventory.instance.GetStashList();

        if (stash == null || stash.Count == 0)
            return;

        foreach (var mapping in questItemUnlocks)
        {
            // 检查是否已解锁
            if (unlockedWeapons.Contains(mapping.weapon))
                continue;

            // 检查是否拥有所有需要的任务道具
            bool hasAllItems = true;

            foreach (var requiredItem in mapping.requiredItems)
            {
                // 在 stash 中查找对应的物品
                InventoryItem inventoryItem = stash.Find(item =>
                    item != null &&
                    item.data != null &&
                    item.data == requiredItem.item
                );

                if (inventoryItem == null || inventoryItem.stackSize < requiredItem.requiredAmount)
                {
                    hasAllItems = false;
                    break;
                }
            }

            // 如果拥有所有道具，解锁武器
            if (hasAllItems)
            {
                // 解锁武器
                unlockedWeapons.Add(mapping.weapon);

                // 从 stash 中扣除所有任务道具
                foreach (var requiredItem in mapping.requiredItems)
                {
                    for (int i = 0; i < requiredItem.requiredAmount; i++)
                    {
                        Inventory.instance.RemoveItem(requiredItem.item);
                    }
                }

                Debug.Log($"任务道具解锁武器：{mapping.weapon.itemName}");

                // 显示解锁提示（单独处理）
                ShowUnlockNotification(mapping.weapon);

                // 触发通用事件更新UI
                onWeaponUnlocked?.Invoke();
            }
        }
    }

    // 专门显示解锁提示的方法
    private void ShowUnlockNotification(ItemData_Weapon weapon)
    {
        // 使用静态实例调用
        if (UI_InGame.instance != null)
        {
            UI_InGame.instance.ShowWeaponUnlockPrompt(weapon);
        }

    }

    public ItemData_Weapon GachaWeapon()
    {
        if (isGachaing)
            return null;

        if (unlockedWeapons.Count == 0)
        {
            Debug.Log("没有可用的武器！");
            return null;
        }

        if (!EnergyManager.instance.ConsumeEnergy(gachaCost))
        {
            Debug.Log("能量不足！");
            return null;
        }

        isGachaing = true;

        int randomIndex = Random.Range(0, unlockedWeapons.Count);
        ItemData_Weapon selectedWeapon = unlockedWeapons[randomIndex];

        Debug.Log("抽到武器：" + selectedWeapon.itemName);
        PlayerManager.instance.player
            .GetComponent<PlayerStats>()
            .EquipWeaponWithTimer(selectedWeapon);

        StartCoroutine(ResetFlag());
        return selectedWeapon;
    }
    private IEnumerator ResetFlag()
    {
        yield return new WaitForSeconds(0.3f);
        isGachaing = false;
    }

    public void LoadData(GameData _data)
    {
        unlockedWeapons.Clear();

        // 从数据库加载武器
        foreach (string weaponId in _data.unlockedWeaponIds)
        {
            ItemData_Weapon weapon = FindWeaponById(weaponId);
            if (weapon != null)
            {
                unlockedWeapons.Add(weapon);
            }
        }

        // 触发事件更新 UI
        onWeaponUnlocked?.Invoke();
    }

    public void SaveData(GameData _data)
    {
        _data.unlockedWeaponIds.Clear();

        foreach (ItemData_Weapon weapon in unlockedWeapons)
        {
            if (weapon != null)
            {
                _data.unlockedWeaponIds.Add(weapon.itemId);
            }
        }
    }

    // 根据 ID 查找武器
    private ItemData_Weapon FindWeaponById(string weaponId)
    {
        // 这里需要从武器数据库中查找
        // 假设武器数据都在 Resources 文件夹下
        ItemData_Weapon[] allWeapons = Resources.LoadAll<ItemData_Weapon>("Weapons");
        foreach (ItemData_Weapon weapon in allWeapons)
        {
            if (weapon.itemId == weaponId)
            {
                return weapon;
            }
        }
        return null;
    }

    //  BOSS 与武器映射
    [System.Serializable]
    public class BossWeaponMapping
    {
        public string bossId;
        public ItemData_Weapon weapon;
    }

    // 任务道具与武器映射
    [System.Serializable]
    public class QuestItemWeaponMapping
    {
        [Header("所需任务道具")]
        public List<RequiredItem> requiredItems = new List<RequiredItem>();

        [Header("解锁的武器")]
        public ItemData_Weapon weapon;
    }

    [System.Serializable]
    public class RequiredItem
    {
        public ItemData item;          // 任务道具类型
        public int requiredAmount = 1; // 需要的数量
    }
}
