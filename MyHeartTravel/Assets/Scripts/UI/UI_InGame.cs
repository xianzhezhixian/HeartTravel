using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_InGame : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    public static UI_InGame instance;

    [Header("抽取提示")]
    [SerializeField] private GameObject gachaPrompt; // 抽取提示 Image
    [SerializeField] private float blinkSpeed = 2f;   // 闪烁速度

    [Header("武器显示")]
    [SerializeField] private Image currentWeaponIcon; // 当前武器图标
    [SerializeField] private TextMeshProUGUI currentWeaponName; // 当前武器名称
    [SerializeField] private TextMeshProUGUI currentWeaponTimer; //武器剩余时间

    private bool wasGachaAvailable = false; // 记录上一帧的状态，避免频繁触发


    [Header("魂信息")]
    [SerializeField] private TextMeshProUGUI currentSouls;
    [SerializeField] private float soulsAmount;
    [SerializeField] private float increaseRate;

    [Header("武器解锁提示")]
    [SerializeField] private GameObject weaponUnlockPrompt; // 武器解锁提示弹窗
    [SerializeField] private TextMeshProUGUI weaponUnlockText; // 显示解锁武器名称
    [SerializeField] private float unlockPromptDuration = 3f; // 提示显示时间
    private Coroutine unlockPromptCoroutine;


    private void Awake()
    {
        instance = this; // 设置静态实例
    }
    void Start()
    {

        // 初始化武器解锁提示
        if (weaponUnlockPrompt != null)
            weaponUnlockPrompt.SetActive(false);

        // 初始化隐藏提示
        if (gachaPrompt != null)
            gachaPrompt.SetActive(false);

        // 初始化武器显示
        UpdateWeaponUI();



        // 订阅武器解锁事件
        if (WeaponGachaManger.instance != null)
            WeaponGachaManger.instance.onWeaponUnlocked += UpdateWeaponUI;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateSoulsUI();

        UpdateWeaponUI(); // 每帧更新武器显示

        UpdateGachaPrompt();// 更新抽取提示

    }

    private void OnDestroy()
    {
        // 取消订阅事件
        if (WeaponGachaManger.instance != null)
            WeaponGachaManger.instance.onWeaponUnlocked -= UpdateWeaponUI;
    }

    // 显示武器解锁提示
    public void ShowWeaponUnlockPrompt(ItemData_Weapon unlockedWeapon)
    {
        if (weaponUnlockPrompt != null && weaponUnlockText != null && unlockedWeapon != null)
        {
            weaponUnlockText.text = unlockedWeapon.itemName;
            weaponUnlockPrompt.SetActive(true);
            AudioManager.instance.PlaySFX(31);
            // 停止之前的协程
            if (unlockPromptCoroutine != null)
                StopCoroutine(unlockPromptCoroutine);

            // 自动隐藏
            unlockPromptCoroutine = StartCoroutine(HideUnlockPrompt());
        }
    }

    private IEnumerator HideUnlockPrompt()
    {
        yield return new WaitForSeconds(unlockPromptDuration);
        if (weaponUnlockPrompt != null)
            weaponUnlockPrompt.SetActive(false);
    }


    // 更新武器显示
    private void UpdateWeaponUI()
    {
        if (playerStats == null)
            return;

        ItemData_Weapon weapon = playerStats.currentWeapon;

        if (weapon != null)
        {
            // 显示武器图标
            if (currentWeaponIcon != null)
            {
                currentWeaponIcon.sprite = weapon.itemIcon;
                currentWeaponIcon.enabled = true;
            }

            // 显示武器名称
            if (currentWeaponName != null)
            {
                currentWeaponName.text = weapon.itemName;
            }

            // 显示剩余时间
            if (currentWeaponTimer != null)
            {
                float remainingTime = playerStats.GetCurrentWeaponRemainingTime();
                currentWeaponTimer.text = remainingTime > 0 ? $"{remainingTime:F1}s" : "";

                // 时间少于3秒时变红
                if (remainingTime <= 3f && remainingTime > 0)
                    currentWeaponTimer.color = Color.red;
                else
                    currentWeaponTimer.color = Color.white;
            }
        }
        else
        {
            // 没有武器时隐藏显示
            if (currentWeaponIcon != null)
                currentWeaponIcon.enabled = false;

            if (currentWeaponName != null)
                currentWeaponName.text = "";

            if (currentWeaponTimer != null)
                currentWeaponTimer.text = "";
        }
    }

    private void UpdateSoulsUI()
    {
        if (soulsAmount < PlayerManager.instance.GetCurrency())
            soulsAmount += increaseRate * Time.deltaTime;
        else
            soulsAmount = PlayerManager.instance.GetCurrency();
        currentSouls.text = ((int)soulsAmount).ToString();
    }

    // 更新抽取提示
    private void UpdateGachaPrompt()
    {
        if (gachaPrompt == null || EnergyManager.instance == null)
            return;

        int currentEnergy = EnergyManager.instance.GetCurrentEnergy();
        bool canGacha = currentEnergy >= WeaponGachaManger.instance.gachaCost;

        // 能量足够时显示提示
        if (canGacha && !wasGachaAvailable)
        {
            gachaPrompt.SetActive(true);
            wasGachaAvailable = true;
        }
        // 能量不足时隐藏提示
        else if (!canGacha && wasGachaAvailable)
        {
            gachaPrompt.SetActive(false);
            wasGachaAvailable = false;
        }

        // 闪烁效果
        if (gachaPrompt.activeSelf)
        {
            float alpha = Mathf.PingPong(Time.time * blinkSpeed, 1f);
            gachaPrompt.GetComponent<Image>().color = new Color(1f, 1f, 1f, alpha);
        }
    }

    //设置图片填充效果，来达到技能显示冷却时间的目的
    private void SetCooldownOf(Image _image)
    {
        if(_image.fillAmount <= 0)
            _image.fillAmount = 1;
    }

    private void CheckCooldownOf(Image _image,float _cooldown)
    {
        if(_image.fillAmount > 0)
            _image.fillAmount -= 1 / _cooldown * Time.deltaTime;
    }
}
