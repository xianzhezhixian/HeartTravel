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

    //[Header("显示设置")]
    //[SerializeField] private bool showOnlyUnlocked = true;

    private List<GameObject> weaponIcons = new List<GameObject>();

    private void Start()
    {
        // 订阅武器解锁事件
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

        // 设置图标
        Image iconImage = iconObj.GetComponent<Image>();
        if (iconImage != null && weapon.itemIcon != null)
        {
            iconImage.sprite = weapon.itemIcon;
            iconImage.color = Color.white;
        }

        // 设置武器名称（可选）
        TextMeshProUGUI nameText = iconObj.GetComponentInChildren<TextMeshProUGUI>();
        if (nameText != null)
        {
            nameText.text = weapon.itemName;
        }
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
