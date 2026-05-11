using UnityEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;


//IPointerDownHandler 用于处理用户在 UI 元素上按下鼠标或触摸的事件
//这个接口包含一个OnPointerDown方法，当用户在 UI 元素上按下鼠标按钮或开始触摸时，这个方法会被调用
public class UI_ItemSlot : MonoBehaviour, IPointerDownHandler,IPointerEnterHandler,IPointerExitHandler
{
    [SerializeField] protected Image itemImage;
    [SerializeField] protected TextMeshProUGUI itemText;

    protected UI ui;
    public InventoryItem item;


    // Start is called before the first frame update

    protected virtual void Start()
    {
        ui = GetComponentInParent<UI>();
    }

    public void UpdateSlot(InventoryItem _newItem)
    {
        item = _newItem;
        itemImage.color = Color.white;
        if (item != null)
        {
            itemImage.sprite = item.data.itemIcon;

            if (item.stackSize > 1)
            {
                itemText.text = item.stackSize.ToString();
            }
            else
            {
                itemText.text = "";
            }
        }
    }

    public void CleanUpSlot()
    {
        item = null;

        itemImage.sprite = null;
        itemImage.color = Color.clear;
        itemText.text = "";

    }
    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if(Input.GetKey(KeyCode.LeftControl))
        {
            Inventory.instance.RemoveItem(item.data);
            return;
        }
        if (item == null)
            return;
        if (item.data.itemType == ItemType.Equipment)
            Inventory.instance.EquipItem(item.data);

        ui.itemToolTip.HideToolTip();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (item == null)
            return;
        ui.itemToolTip.ShowToolTip(item.data as ItemData_Equipment);
        Vector2 tipPosition = ui.GetTipPositionByMouse();
        ui.itemToolTip.transform.position = tipPosition;    
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(item == null)
            return;

        ui.itemToolTip.HideToolTip();
    }
}
