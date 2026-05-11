using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class UI_VolumSlider : MonoBehaviour
{
    public Slider slider;
    public string parametr;

    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private float multiplier;

    [SerializeField] private float defaultValue = 0.75f;

    private void Start()
    {
        // 设置默认值
        if (slider != null)
        {
            slider.value = defaultValue;
            // 立即应用到音频混合器
            SliderValue(defaultValue);
        }
    }

    public void SliderValue(float _value) => audioMixer.SetFloat(parametr, Mathf.Log(_value) * multiplier);

    public void LoadSlider(float _value)
    {
        if(_value >= 0.001f)
            slider.value = _value;
    }
}
