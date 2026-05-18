using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [Header("层设置")]
    public float parallaxFactor = 0.5f;
    public bool loopHorizontal = true;
    public bool loopVertical = false;

    [Header("子物体自动设置")]
    public bool autoSetupChildren = true;
    public float childParallaxMultiplier = 0.1f;

    void Start()
    {
        if (autoSetupChildren)
        {
            SetupChildren();
        }
    }

    void SetupChildren()
    {
        foreach (Transform child in transform)
        {
            ParallaxBackground parallax = child.GetComponent<ParallaxBackground>();
            if (parallax == null)
            {
                parallax = child.gameObject.AddComponent<ParallaxBackground>();
            }

            // 根据层级深度自动计算视差系数
            int depth = child.GetSiblingIndex();
            parallax.parallaxMultiplier = parallaxFactor + (depth * childParallaxMultiplier);
            parallax.enableLooping = loopHorizontal;
        }
    }
}
