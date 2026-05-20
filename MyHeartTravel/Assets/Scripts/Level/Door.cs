using UnityEngine;

public class Door : MonoBehaviour
{
    [Header("门设置")]
    [SerializeField] private Sprite doorOpenSprite;     // 门开启时的精灵
    [SerializeField] private Sprite doorClosedSprite;   // 门关闭时的精灵
    [SerializeField] private bool startOpen = false;    // 初始状态
    [SerializeField] private bool blocksMovement = true; // 是否阻挡移动

    private SpriteRenderer spriteRenderer;
    private Collider2D doorCollider;
    private bool isOpen = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        doorCollider = GetComponent<Collider2D>();
        isOpen = startOpen;
        UpdateDoorVisual();
    }

    // 开门
    public void OpenDoor()
    {
        if (isOpen) return;

        isOpen = true;
        UpdateDoorVisual();

        Debug.Log("门已打开");
    }

    // 关门
    public void CloseDoor()
    {
        if (!isOpen) return;

        isOpen = false;
        UpdateDoorVisual();

        Debug.Log("门已关闭");
    }

    // 切换门状态
    public void ToggleDoor()
    {
        if (isOpen)
            CloseDoor();
        else
            OpenDoor();
    }

    // 更新门的外观和碰撞
    private void UpdateDoorVisual()
    {
        // 更新精灵
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = isOpen ? doorOpenSprite : doorClosedSprite;
        }

        // 更新碰撞（如果阻挡移动）
        if (doorCollider != null && blocksMovement)
        {
            doorCollider.enabled = !isOpen; // 门开时关闭碰撞，门关时开启碰撞
        }
    }

    // 公共方法：获取当前状态
    public bool IsOpen() => isOpen;
}