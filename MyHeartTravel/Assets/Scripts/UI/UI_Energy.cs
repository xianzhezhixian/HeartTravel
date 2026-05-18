using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Energy : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private Slider energySlider;

    private void Start()
    {
        // 订阅能量变化事件
        EnergyManager.instance.OnEnergyChanged += UpdateEnergyUI;

        // 初始化UI
        UpdateEnergyUI(EnergyManager.instance.GetCurrentEnergy(),
                      EnergyManager.instance.GetMaxEnergy());
    }

    private void UpdateEnergyUI(int currentEnergy, int maxEnergy)
    {
        if (energySlider != null)
        {
            energySlider.maxValue = maxEnergy;
            energySlider.value = currentEnergy;
        }
    }

    private void OnDestroy()
    {
        // 取消订阅，防止内存泄漏
        if (EnergyManager.instance != null)
            EnergyManager.instance.OnEnergyChanged -= UpdateEnergyUI;
    }
}
