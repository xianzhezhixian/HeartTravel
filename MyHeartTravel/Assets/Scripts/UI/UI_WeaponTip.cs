using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_WeaponTip : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI weaponNameText;
    [SerializeField] private TextMeshProUGUI weaponInfoText;
    [SerializeField] private Image weaponIcon;
    public void SetWeaponTip(ItemData_Weapon _weapon)
    {
        weaponNameText.text = _weapon.itemName;
        weaponInfoText.text = _weapon.introduceDescription;
        weaponIcon.sprite = _weapon.itemIcon;
    }
}
