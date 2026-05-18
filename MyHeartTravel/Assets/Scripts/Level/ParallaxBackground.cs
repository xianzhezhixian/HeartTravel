using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [Header("视差设置")]
    [Range(0f, 1f)]
    [Tooltip("0 = 静止，1 = 与相机同步移动")]
    public float parallaxMultiplier = 0.5f;

    [Header("循环设置")]
    public bool enableLooping = true;
    public float textureUnitSizeX;
    public float textureUnitSizeY;

    [Header("调试")]
    public bool showDebugInfo = false;

    private Transform cameraTransform;
    private Vector3 lastCameraPosition;
    private float startPositionX;
    private float startPositionY;

    void Start()
    {
        cameraTransform = Camera.main.transform;
        lastCameraPosition = cameraTransform.position;
        startPositionX = transform.position.x;
        startPositionY = transform.position.y;

        // 自动计算纹理尺寸（用于循环）
        if (enableLooping)
        {
            Sprite sprite = GetComponent<SpriteRenderer>().sprite;
            Texture2D texture = sprite.texture;

            // 计算世界空间中的纹理尺寸
            textureUnitSizeX = (texture.width / sprite.pixelsPerUnit) * transform.localScale.x;
            textureUnitSizeY = (texture.height / sprite.pixelsPerUnit) * transform.localScale.y;
        }
    }

    void LateUpdate()
    {
        // 计算相机移动距离
        float deltaX = cameraTransform.position.x - lastCameraPosition.x;
        float deltaY = cameraTransform.position.y - lastCameraPosition.y;

        // 计算视差偏移
        float parallaxX = deltaX * parallaxMultiplier;
        float parallaxY = deltaY * parallaxMultiplier;

        // 移动背景
        transform.position += new Vector3(parallaxX, parallaxY, 0);

        // 更新最后相机位置
        lastCameraPosition = cameraTransform.position;

        // 循环背景
        if (enableLooping)
        {
            HandleLooping();
        }

        // 调试信息
        if (showDebugInfo)
        {
            Debug.Log($"Layer: {gameObject.name}, Position: {transform.position}, Delta: ({deltaX}, {deltaY})");
        }
    }

    private void HandleLooping()
    {
        // X轴循环
        if (Mathf.Abs(cameraTransform.position.x - transform.position.x) >= textureUnitSizeX)
        {
            float offsetX = (cameraTransform.position.x - transform.position.x) % textureUnitSizeX;
            transform.position = new Vector3(startPositionX + offsetX, transform.position.y, transform.position.z);
        }

        // Y轴循环（如果需要）
        if (Mathf.Abs(cameraTransform.position.y - transform.position.y) >= textureUnitSizeY)
        {
            float offsetY = (cameraTransform.position.y - transform.position.y) % textureUnitSizeY;
            transform.position = new Vector3(transform.position.x, startPositionY + offsetY, transform.position.z);
        }
    }

    // 编辑器可视化
    private void OnDrawGizmosSelected()
    {
        if (!enableLooping) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(textureUnitSizeX, textureUnitSizeY, 0)
        );
    }
}
