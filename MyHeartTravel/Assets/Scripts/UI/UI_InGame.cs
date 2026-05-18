using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_InGame : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Slider slider;

    [SerializeField] private Image dashImage;
    [SerializeField] private Image parryImage;
    [SerializeField] private Image crystalImage;
    [SerializeField] private Image swordImage;
    [SerializeField] private Image blackholeImage;
    [SerializeField] private Image flaskImage;

    [Header("抽取提示")]
    [SerializeField] private GameObject gachaPrompt; // 抽取提示 Image
    [SerializeField] private float blinkSpeed = 2f;   // 闪烁速度

    [Header("武器显示")]
    [SerializeField] private Image currentWeaponIcon; // 当前武器图标
    [SerializeField] private TextMeshProUGUI currentWeaponName; // 当前武器名称
    [SerializeField] private TextMeshProUGUI currentWeaponTimer; //武器剩余时间

    private SkillManager skills;
    private bool wasGachaAvailable = false; // 记录上一帧的状态，避免频繁触发


    [Header("魂信息")]
    [SerializeField] private TextMeshProUGUI currentSouls;
    [SerializeField] private float soulsAmount;
    [SerializeField] private float increaseRate;

    void Start()
    {
        if(playerStats != null)
            playerStats.onHealthChanged += UpdateHealthUI;

       skills = SkillManager.instance;
        // 初始化隐藏提示
        if (gachaPrompt != null)
            gachaPrompt.SetActive(false);

        // 初始化武器显示
        UpdateWeaponUI();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateSoulsUI();

        UpdateWeaponUI(); // 每帧更新武器显示

        UpdateGachaPrompt();// 更新抽取提示

        if (Input.GetKeyDown(KeyCode.LeftShift) && skills.dash.dashUnlocked)
            SetCooldownOf(dashImage);

        if (Input.GetKeyDown(KeyCode.Q) && skills.parry.parryUnlocked)
            SetCooldownOf(parryImage);

        if (Input.GetKeyDown(KeyCode.F) && skills.crystal.crystalUnlocked)
            SetCooldownOf(crystalImage);

        if (Input.GetKeyDown(KeyCode.Mouse1) && skills.sword.swordUnlocked)
            SetCooldownOf(swordImage);

        if (Input.GetKeyDown(KeyCode.R) && skills.blackhole.blackholeUnlocked)
            SetCooldownOf(blackholeImage);

        //if (Input.GetKeyDown(KeyCode.Alpha1) && Inventory.instance.GetEquipment(EquipmentType.Flask) != null)
        //    SetCooldownOf(flaskImage);

        CheckCooldownOf(dashImage, skills.dash.cooldown);
        CheckCooldownOf(parryImage, skills.parry.cooldown);
        CheckCooldownOf(crystalImage, skills.crystal.cooldown);
        CheckCooldownOf(swordImage, skills.sword.cooldown);
        CheckCooldownOf(blackholeImage, skills.blackhole.cooldown);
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

    private void UpdateHealthUI()
    {
        slider.maxValue = playerStats.GetMaxHealthValue();
        slider.value = playerStats.currentHealth;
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
