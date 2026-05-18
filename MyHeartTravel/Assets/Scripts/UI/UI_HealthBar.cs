using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_HealthBar : MonoBehaviour
{
    private Entity entity;
    private CharacterStats myStats;
    private RectTransform myTransform;
    private Slider slider;

    private void Start()
    {
        myTransform = GetComponent<RectTransform>();
        entity = GetComponentInParent<Entity>();
        slider = GetComponentInChildren<Slider>();
        myStats = GetComponentInParent<CharacterStats>();


        entity.onFlipped += FilpUI;
        myStats.onHealthChanged += UpdateHealthUI;

        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (myStats == null)
        {
            Debug.LogError("myStats 是 null！");
            return;
        }

        if (slider == null)
        {
            Debug.LogError("slider 是 null！");
            return;
        }

        int maxHealth = myStats.GetMaxHealthValue();
        int currentHealth = myStats.currentHealth;

        slider.maxValue = myStats.GetMaxHealthValue();
        slider.value = myStats.currentHealth;
    }


    private void FilpUI()
    {
        myTransform.Rotate(0, 180, 0);
    }
    /// <summary>
    /// 当 UI_HealthBar 脚本被禁用时调用此方法。
    /// 该方法用于解除对 entity.onFlipped 和 myStats.onHealthChanged 事件的订阅，
    /// 以避免不必要的方法调用和内存泄漏。
    /// </summary>
    private void OnDisable()
    {
        if (entity != null)
            entity.onFlipped -= FilpUI;
        if (myStats != null)
            myStats.onHealthChanged -= UpdateHealthUI;
    }

  
}
