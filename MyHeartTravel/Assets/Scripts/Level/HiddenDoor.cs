using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class HiddenDoor : MonoBehaviour
{
    [Header("门设置")]
    public int requiredHits = 3; // 需要攻击几次才能打破
    private int currentHits = 0; // 当前被攻击次数

    public Sprite terrainSprite; // 伪装成地形的精灵
    public Sprite crackedSprite1; // 第一次裂缝
    public Sprite crackedSprite2; // 第二次裂缝
    public Sprite destroyedSprite; // 被破坏后的精灵

    [Header("震动设置")]
    public float shakeIntensity = 0.1f;
    public float shakeDuration = 0.2f;

    [Header("灯光控制")]
    public LightZone lightZone;

    [Header("特效")]
    public ParticleSystem destroyVFX;
    public AudioClip hitSound;
    public AudioClip destroySound;

    private SpriteRenderer sr;
    private Collider2D col;
    private bool isDestroyed = false;
    private Camera mainCamera;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        mainCamera = Camera.main;

        // 初始伪装成地形

        sr.sprite = terrainSprite;
        col.isTrigger = false; // 阻挡玩家
        currentHits = 0;
    }

    // 受到伤害
    public void TakeDamage(int damage)
    {
        if (isDestroyed) return;

        currentHits++;

        // 播放受击效果
        StartCoroutine(HitEffect());

        // 播放音效
        if (hitSound != null)
            AudioSource.PlayClipAtPoint(hitSound, transform.position);

        // 根据攻击次数更换精灵
        UpdateDoorSprite();

        // 检查是否被破坏
        if (currentHits >= requiredHits)
        {
            StartCoroutine(DestroyDoorSequence());
        }
    }
    // 受击效果（震动 + 变色）
    private IEnumerator HitEffect()
    {
        // 震动效果
        Vector3 originalPos = transform.position;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-shakeIntensity, shakeIntensity);
            float y = Random.Range(-shakeIntensity, shakeIntensity);
            transform.position = originalPos + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPos;

        // 变色效果
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = Color.white;
    }

    // 根据攻击次数更新门的精灵
    private void UpdateDoorSprite()
    {
        if (currentHits == 0)
            sr.sprite = terrainSprite;
        else if (currentHits == 1)
            sr.sprite = crackedSprite1;
        else if (currentHits == 2)
            sr.sprite = crackedSprite2;
    }
    // 破坏门序列
    private IEnumerator DestroyDoorSequence()
    {
        isDestroyed = true;

        // 播放破坏特效
        if (destroyVFX != null)
            destroyVFX.Play();

        //// 播放破坏音效
        //if (destroySound != null)
        //    AudioSource.PlayClipAtPoint(destroySound, transform.position);

        // 切换到破坏后的精灵
        sr.sprite = destroyedSprite;

        // 等待特效播放
        yield return new WaitForSeconds(0.1f);

        // 禁用碰撞体，允许玩家通过
        col.isTrigger = true;

        // 激活灯光区域
        if (lightZone != null)
            lightZone.Activate();

        // 触发事件
        GameEvents.instance?.TriggerDoorDestroyed(gameObject);
    }

    // 重置门状态（用于新游戏）
    public void ResetDoor()
    {
        currentHits = 0;
        isDestroyed = false;
        sr.sprite = terrainSprite;
        col.isTrigger = false;

        if (lightZone != null)
            lightZone.Deactivate();
    }
}
