using UnityEngine;
using UnityEngine.UI;

public class UI_Heart : MonoBehaviour
{
    [Header("UI元素")]
    [SerializeField] private GameObject heartPrefab;  // 心形预制体
    [SerializeField] private Transform heartsContainer; // 心形容器

    [Header("心形Sprite")]
    [SerializeField] private Sprite heartFull;          // 满心Sprite
    [SerializeField] private Sprite heartEmpty;         // 空心Sprite

    private Image[] heartImages;  // 存储所有心形Image组件
    private PlayerStats playerStats;  // 玩家统计数据

    private void Start()
    {
        // 获取玩家统计数据
        playerStats = Object.FindFirstObjectByType<PlayerStats>();
        if (playerStats == null)
        {
            Debug.LogError("找不到PlayerStats！");
            return;
        }

        // 初始化心形UI
        InitializeHearts();

        // 订阅生命值变化事件
        playerStats.onPlayerHeartsChanged += UpdateHearts;

        // 初始更新
        UpdateHearts(playerStats.hearts.currentHearts, playerStats.hearts.maxHearts);
    }

    private void OnDestroy()
    {
        // 取消订阅事件
        if (playerStats != null)
        {
            playerStats.onPlayerHeartsChanged -= UpdateHearts;
        }
    }

    // 初始化心形UI
    private void InitializeHearts()
    {
        // 清除现有心形
        foreach (Transform child in heartsContainer)
        {
            Destroy(child.gameObject);
        }

        int maxHearts = playerStats.hearts.maxHearts;
        heartImages = new Image[maxHearts];

        // 创建心形图标
        for (int i = 0; i < maxHearts; i++)
        {
            GameObject heartGO = Instantiate(heartPrefab, heartsContainer);
            Image heartImage = heartGO.GetComponent<Image>();

            if (heartImage == null)
            {
                heartImage = heartGO.AddComponent<Image>();
            }

            heartImages[i] = heartImage;
        }
    }

    // 更新心形显示
    private void UpdateHearts(int currentHearts, int maxHearts)
    {
        // 如果心数上限变化，重新初始化
        if (heartImages == null || heartImages.Length != maxHearts)
        {
            InitializeHearts();
        }

        // 更新每个心形的显示
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (i < currentHearts)
            {
                // 满心
                heartImages[i].sprite = heartFull;
                heartImages[i].enabled = true;
            }
            else
            {
                // 空心
                heartImages[i].sprite = heartEmpty;
                heartImages[i].enabled = true;
            }
        }
    }

}
