using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_WeaponPool : MonoBehaviour
{
    [Header("UI 引用")]
    [SerializeField] private GameObject weaponIconPrefab;
    [SerializeField] private Transform weaponGrid;

    private List<GameObject> weaponIcons = new List<GameObject>();

    private void Start()
    {
        // 订阅武器解锁事件 - 现在接收武器参数
        if (WeaponGachaManger.instance != null)
            WeaponGachaManger.instance.onWeaponUnlocked += UpdateWeaponUI;

        // 初始化 UI
        UpdateWeaponUI();
    }

    private void OnDestroy()
    {
        if (WeaponGachaManger.instance != null)
            WeaponGachaManger.instance.onWeaponUnlocked -= UpdateWeaponUI;
    }


    public void UpdateWeaponUI()
    {
        // 清空现有图标
        ClearWeaponIcons();

        // 获取已解锁的武器
        if (WeaponGachaManger.instance == null)
            return;

        List<ItemData_Weapon> unlockedWeapons = WeaponGachaManger.instance.unlockedWeapons;

        // 创建武器图标
        foreach (ItemData_Weapon weapon in unlockedWeapons)
        {
            CreateWeaponIcon(weapon);
        }
    }

    private void CreateWeaponIcon(ItemData_Weapon weapon)
    {
        GameObject iconObj = Instantiate(weaponIconPrefab, weaponGrid);
        weaponIcons.Add(iconObj);

        // 获取或添加WeaponSlot组件
        WeaponSlot weaponSlot = iconObj.GetComponent<WeaponSlot>();
        if (weaponSlot == null)
            weaponSlot = iconObj.AddComponent<WeaponSlot>();

        // 设置WeaponSlot的引用
        weaponSlot.weaponImage = iconObj.GetComponent<Image>();
        weaponSlot.weapon = weapon;

        // 更新武器槽
        weaponSlot.UpdateWeaponSlot(weapon);
    }

    private void ClearWeaponIcons()
    {
        foreach (GameObject icon in weaponIcons)
        {
            Destroy(icon);
        }
        weaponIcons.Clear();
    }
}