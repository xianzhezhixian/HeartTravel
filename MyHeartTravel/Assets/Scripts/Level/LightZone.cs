using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;
using UnityEngine;

public class LightZone : MonoBehaviour
{
    [Header("灯光控制")]
    [SerializeField] private Light2D globalLight;
    [SerializeField] private Light2D[] pointLights;
    [SerializeField] private float fadeInSpeed = 1f;

    [Header("雾效遮罩")]
    [SerializeField] private GameObject fogOfWar;

    private bool isActivated = false;

    void Start()
    {
        // 初始关闭所有灯光
        SetLightsIntensity(0f);

        if (fogOfWar != null)
            fogOfWar.SetActive(true);
    }

    // 激活灯光
    public void Activate()
    {
        if (isActivated) return;
        isActivated = true;

        StartCoroutine(FadeInLights());
    }

    // 关闭灯光
    public void Deactivate()
    {
        if (!isActivated) return;
        isActivated = false;

        StartCoroutine(FadeOutLights());
    }

    // 渐亮效果
    private IEnumerator FadeInLights()
    {
        float t = 0f;
        float startIntensity = GetCurrentIntensity();

        while (t < 1f)
        {
            t += Time.deltaTime * fadeInSpeed;
            float intensity = Mathf.Lerp(startIntensity, 1f, t);
            SetLightsIntensity(intensity);
            yield return null;
        }

        // 关闭雾效
        if (fogOfWar != null)
            fogOfWar.SetActive(false);
    }

    // 渐暗效果
    private IEnumerator FadeOutLights()
    {
        float t = 0f;
        float startIntensity = GetCurrentIntensity();

        while (t < 1f)
        {
            t += Time.deltaTime * fadeInSpeed;
            float intensity = Mathf.Lerp(startIntensity, 0f, t);
            SetLightsIntensity(intensity);
            yield return null;
        }

        // 开启雾效
        if (fogOfWar != null)
            fogOfWar.SetActive(true);
    }

    // 设置灯光强度
    private void SetLightsIntensity(float intensity)
    {
        if (globalLight != null)
            globalLight.intensity = intensity;

        foreach (var light in pointLights)
        {
            if (light != null)
                light.intensity = intensity;
        }
    }

    // 获取当前灯光强度
    private float GetCurrentIntensity()
    {
        if (globalLight != null)
            return globalLight.intensity;

        if (pointLights.Length > 0 && pointLights[0] != null)
            return pointLights[0].intensity;

        return 0f;
    }
}
