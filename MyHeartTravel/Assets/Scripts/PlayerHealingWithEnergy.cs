using UnityEngine;

public class PlayerHealingWithEnergy : MonoBehaviour
{
    [Header("治疗设置")]
    [SerializeField] private float holdTimeRequired = 0.5f; // 需要长按的时间
    [SerializeField] private int energyCost = 20; // 消耗的能量
    [SerializeField] private KeyCode healKey = KeyCode.E; // 治疗按键

    [Header("蓄力特效")]
    [SerializeField] private ParticleSystem chargeEffect;

    private float holdTimer = 0f;
    private bool isHolding = false;
    private PlayerStats playerStats;
    private EnergyManager energyManager;
    private bool isCharging = false;


    private void Start()
    {
        // 获取组件引用
        playerStats = FindFirstObjectByType<PlayerStats>();
        energyManager = EnergyManager.instance;
        chargeEffect?.Stop();
    }

    private void Update()
    {
         HandleChargeInput();
    }

    private void HandleChargeInput()
    {
        // 按下 E
        if (Input.GetKeyDown(healKey))
        {
            if (!energyManager.HasEnoughEnergy(energyCost))
            {
                Debug.Log("能量不足，无法蓄力");
                return;
            }

            StartCharging();
        }

        // 持续按住
        if (Input.GetKey(healKey) && isCharging)
        {
            holdTimer += Time.deltaTime;

            if (holdTimer >= holdTimeRequired)
            {
                FinishCharging();
            }
        }

        // 提前松手
        if (Input.GetKeyUp(healKey) && isCharging)
        {
            CancelCharging();
        }
    }

    private void StartCharging()
    {
        if (playerStats.hearts.currentHearts >= playerStats.hearts.maxHearts)
        {
            Debug.Log("心已满，无法治疗");
            return;
        }

        isCharging = true;
        holdTimer = 0f;

        chargeEffect?.Play();
        //animator?.SetBool("Charging", true);
    }

    private void FinishCharging()
    {
        isCharging = false;
        chargeEffect?.Stop();
        //animator?.SetBool("Charging", false);

        if (energyManager.ConsumeEnergy(energyCost))
        {
            playerStats.hearts.GainHeart();
            playerStats.onPlayerHeartsChanged?.Invoke(
                playerStats.hearts.currentHearts,
                playerStats.hearts.maxHearts
            );

            Debug.Log("蓄力完成，恢复 1 颗心");
        }
    }

    private void CancelCharging()
    {
        isCharging = false;
        holdTimer = 0f;

        chargeEffect?.Stop();
        //animator?.SetBool("Charging", false);

        Debug.Log("蓄力取消");
    }
}