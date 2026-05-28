using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class WeaponSlot : MonoBehaviour, IPointerDownHandler
{
    public Image weaponImage;

    protected UI ui;
    public ItemData_Weapon weapon;

    protected virtual void Start()
    {
        ui = GetComponentInParent<UI>();
    }

    public void UpdateWeaponSlot(ItemData_Weapon _newWeapon)
    {
        weapon = _newWeapon;
        weaponImage.color = Color.white;

        if (weapon != null)
        {
            weaponImage.sprite = weapon.itemIcon;
        }
    }

    public void CleanUpSlot()
    {
        weapon = null;
        weaponImage.sprite = null;
        weaponImage.color = Color.clear;
    }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (weapon == null)
            return;

        ui.weaponTip.SetWeaponTip(weapon);
    }
}