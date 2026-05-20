using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Lever : MonoBehaviour
{
    [Header("存档设置")]
    [SerializeField] private string leverID;

    [Header("开关设置")]
    [SerializeField] private Sprite leverOnSprite;    // 开启状态的精灵
    [SerializeField] private Sprite leverOffSprite;   // 关闭状态的精灵
    [SerializeField] private bool startOn = false;   // 初始状态

    [Header("门控制")]
    [SerializeField] private Door controlledDoor;     // 要控制的门

    [Header("事件")]
    public UnityEvent onLeverTurnedOn;              // 开关打开时触发
    public UnityEvent onLeverTurnedOff;             // 开关关闭时触发

    [Header("按键提示UI")]
    [SerializeField] private GameObject keyPromptPanel;
    [SerializeField] private float promptDisplayTime = 3f; // 提示显示时间（秒）
    [SerializeField] private bool autoHidePrompt = true;   // 是否自动隐藏提示

    private SpriteRenderer spriteRenderer;
    private bool isPlayerInRange = false;
    private bool isOn = false;
    private Coroutine hidePromptCoroutine; // 用于存储协程引用

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        isOn = startOn;
        UpdateLeverVisual();
        // 初始时隐藏提示
        if (keyPromptPanel != null)
            keyPromptPanel.SetActive(false);
    }

    private void Update()
    {
        // 玩家在范围内且按下E键
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            ToggleLever();
        }
    }

    [ContextMenu("Generate Lever ID")]
    private void GenerateId()
    {
        leverID = System.Guid.NewGuid().ToString();
    }

    // 切换开关状态
    public void ToggleLever()
    {
        isOn = !isOn;
        UpdateLeverVisual();

        // 控制门
        if (controlledDoor != null)
        {
            if (isOn)
                controlledDoor.OpenDoor();
            else
                controlledDoor.CloseDoor();
        }

        // 触发事件
        if (isOn)
            onLeverTurnedOn?.Invoke();
        else
            onLeverTurnedOff?.Invoke();

        Debug.Log($"拉杆已{(isOn ? "开启" : "关闭")}");
    }

    // 更新拉杆外观
    private void UpdateLeverVisual()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = isOn ? leverOnSprite : leverOffSprite;
        }
    }

    // 玩家进入触发区
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            ShowInteractionHint(true);
        }
    }

    // 玩家离开触发区
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            ShowInteractionHint(false);
        }
    }

    // 显示交互提示
    private void ShowInteractionHint(bool show)
    {
        if (keyPromptPanel == null)
            return;

        // 停止之前的协程（如果存在）
        if (hidePromptCoroutine != null)
        {
            StopCoroutine(hidePromptCoroutine);
            hidePromptCoroutine = null;
        }

        if (show)
        {
            // 显示提示
            keyPromptPanel.SetActive(true);

            // 如果需要自动隐藏，启动协程
            if (autoHidePrompt)
            {
                hidePromptCoroutine = StartCoroutine(HidePromptAfterDelay());
            }
        }
        else
        {
            // 立即隐藏提示
            keyPromptPanel.SetActive(false);
        }
    }

    // 协程：延迟隐藏提示
    private IEnumerator HidePromptAfterDelay()
    {
        // 等待指定的时间
        yield return new WaitForSeconds(promptDisplayTime);

        // 隐藏提示
        if (keyPromptPanel != null)
        {
            keyPromptPanel.SetActive(false);
        }

        hidePromptCoroutine = null;
    }

    public void SetLeverState(bool state)
    {
        isOn = state;
        UpdateLeverVisual();

        if (controlledDoor != null)
        {
            if (isOn)
                controlledDoor.OpenDoor();
            else
                controlledDoor.CloseDoor();
        }
    }
    public bool GetLeverState() => isOn;
    public string GetLeverID() => leverID;

    // 公共方法：获取当前状态
    public bool IsOn() => isOn;

}