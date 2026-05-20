using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_ItemTip : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemDescText;
    [SerializeField] private Image itemIcon;

    public void SetItemTip(ItemData _item)
    {
        itemNameText.text = _item.itemName;
        itemDescText.text = _item.introduceDescription;
        itemIcon.sprite = _item.itemIcon;
    }
}
