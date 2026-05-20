using System.Collections;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;
using UnityEngine;

public class LightZone : MonoBehaviour
{
    [Header("雾效遮罩")]
    [SerializeField] private GameObject fogOfWar;

    [Header("内部灯光数组 (如果没有自动找到，请在这里手动赋值)")]
    [SerializeField] private Light2D[] pointLights; // 保留这个变量，以防万一

    private bool isActivated = false;
    private float fadeInSpeed = 1f; // 可以在面板上调整速度

    void Start()
    {
        // 【关键修改】如果数组是空的，就自动把“我(Torch)下面的所有 Light2D”找出来
        if (pointLights == null || pointLights.Length == 0)
        {
            pointLights = GetComponentsInChildren<Light2D>();
        }

        // 初始状态设置
        SetLightsIntensity(0f);

        if (fogOfWar != null)
            fogOfWar.SetActive(true);
    }

    public void Activate()
    {
        if (isActivated) return;
        isActivated = true;
        StartCoroutine(FadeInLights());
    }

    public void Deactivate()
    {
        if (!isActivated) return;
        isActivated = false;
        StartCoroutine(FadeOutLights());
    }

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

    private void SetLightsIntensity(float intensity)
    {
        // 【关键修改】如果没有灯光，就不执行，防止报错
        if (pointLights == null) return;

        foreach (var light in pointLights)
        {
            if (light != null)
                light.intensity = intensity;
        }
    }

    private float GetCurrentIntensity()
    {
        if (pointLights != null && pointLights.Length > 0 && pointLights[0] != null)
            return pointLights[0].intensity;
        return 0f;
    }
}
