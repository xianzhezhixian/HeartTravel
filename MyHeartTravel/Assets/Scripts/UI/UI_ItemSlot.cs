using UnityEngine.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_ItemSlot : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private Image itemImage;
    [SerializeField] private TextMeshProUGUI itemText;

    protected UI ui;
    public InventoryItem item { get; private set; }

    private static readonly Color SlotVisible = new Color(1, 1, 1, 1);
    private static readonly Color SlotHidden = new Color(1, 1, 1, 0);

    protected virtual void Start()
    {
        ui = GetComponentInParent<UI>();
        if (itemImage != null)
            itemImage.preserveAspect = true;
    }

    public void UpdateSlot(InventoryItem newItem)
    {
        item = newItem;

        if (itemImage == null)
        {
            Debug.LogError($"{gameObject.name}: itemImage Î´¸³Öµ£¡");
            return;
        }

        bool isEmpty = newItem == null || newItem.data == null;

        if (isEmpty)
        {
            itemImage.sprite = null;
            itemImage.color = SlotHidden;
            if (itemText != null) itemText.text = "";
        }
        else
        {
            itemImage.sprite = newItem.data.itemIcon;
            itemImage.color = SlotVisible;
            itemImage.preserveAspect = true;

            if (itemText != null)
                itemText.text = newItem.stackSize > 1 ? newItem.stackSize.ToString() : "";
        }
    }

    public void CleanUpSlot()
    {
        item = null;

        if (itemImage != null)
        {
            itemImage.sprite = null;
            itemImage.color = SlotHidden;
        }
        if (itemText != null)
            itemText.text = "";
    }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (item == null || ui == null) return;
        ui.itemTip.SetItemTip(item.data);
    }
}
