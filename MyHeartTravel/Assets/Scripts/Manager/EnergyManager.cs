using UnityEngine;
using System;

public class EnergyManager : MonoBehaviour,ISaveManager
{
    public static EnergyManager instance;

    [Header("能量设置")]
    [SerializeField] private int maxEnergy = 100;
    [SerializeField] private int currentEnergy = 0;

    // 能量变化事件（用于更新UI）
    public event Action<int, int> OnEnergyChanged;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        // 初始化能量
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }

    // 增加能量
    public void AddEnergy(int amount)
    {
        int newEnergy = currentEnergy + amount;

        // 检查是否溢出
        if (newEnergy > maxEnergy)
        {
            // 计算溢出的能量
            int overflowAmount = newEnergy - maxEnergy;

            // 将溢出的能量转换为货币
            if (PlayerManager.instance != null)
            {
                PlayerManager.instance.currency += overflowAmount;
                Debug.Log($"能量溢出 {overflowAmount}，已转换为货币");
            }

            // 能量设为最大值
            currentEnergy = maxEnergy;
        }
        else
        {
            currentEnergy = newEnergy;
        }

        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);

    }

    // 消耗能量
    public bool ConsumeEnergy(int amount)
    {
        if (currentEnergy >= amount)
        {
            currentEnergy -= amount;
            OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);

     
            return true;
        }

        Debug.Log($"能量不足！需要 {amount}，当前只有 {currentEnergy}");
        return false;
    }

    // 检查是否有足够能量
    public bool HasEnoughEnergy(int amount)
    {
        return currentEnergy >= amount;
    }

    // 获取当前能量
    public int GetCurrentEnergy() => currentEnergy;

    // 获取最大能量
    public int GetMaxEnergy() => maxEnergy;

    //新增：重置能量（归零）
    public void ResetEnergy()
    {
        currentEnergy = 0;
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
        Debug.Log("能量已归零");
    }


    public void LoadData(GameData _data)
    {
        currentEnergy = _data.currentEnergy;
        maxEnergy = _data.maxEnergy;

        // 触发事件更新 UI
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }


    public void SaveData(GameData _data)
    {
        _data.currentEnergy = currentEnergy;
        _data.maxEnergy = maxEnergy;
    }
}