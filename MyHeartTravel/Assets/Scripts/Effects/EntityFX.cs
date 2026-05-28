using System.Collections;
using Unity.Cinemachine;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EntityFX : MonoBehaviour
{
    protected Player player;
    protected SpriteRenderer sr;

    [Header("弹出文本")]
    [SerializeField] private GameObject popUpTextPrefab;
    [Space]
    [Header("屏幕抖动")]
    private CinemachineImpulseSource screenShake;
    [SerializeField] private float shakeMultiplier;
    public Vector3 shakeSwordImpact;
    public Vector3 shakeHighDamage;

 




    [Header("残像特效")]
    [SerializeField] private GameObject afterImagePrefab;
    [SerializeField] private float colorLooseRate;
    [SerializeField] private float afterImageCooldown;
    private float afterImageCooldownTimer;

    [Header("快速闪动特效")]
    [SerializeField] private float flashDuration;
    [SerializeField] private Material hitMat;
    private Material originalMat;


    [Header("攻击特效")]
    [SerializeField] private GameObject hitFX;
    [SerializeField] private GameObject criticalHitFX;

    [Space]
    [SerializeField] private ParticleSystem dustFX;

    protected virtual void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        player = PlayerManager.instance.player;
        screenShake = GetComponent<CinemachineImpulseSource>();
        originalMat = sr.material;


    }
    private void Update()
    {
        afterImageCooldownTimer-= Time.deltaTime;

   
    }


    public void CreatePopUpText(string text, Color? color = null)
    {
        if (popUpTextPrefab == null)
            return;

        // 随机偏移
        Vector3 offset = new Vector3(
            Random.Range(-0.5f, 0.5f),
            Random.Range(0.5f, 1.5f),
            0
        );

        GameObject go = Instantiate(
            popUpTextPrefab,
            transform.position + offset,
            Quaternion.identity
        );

        PopupTextFx popup = go.GetComponent<PopupTextFx>();
        if (popup != null)
        {
            popup.SetText(text);

            if (color.HasValue)
                popup.SetColor(color.Value);
        }
    }

    public void ScreenShake(Vector3 _shakePower)
    {

        screenShake.DefaultVelocity = new Vector3(_shakePower.x * player.facingDir,_shakePower.y)*shakeMultiplier;
        screenShake.GenerateImpulse();
    }

    public void CreateAfterImage()
    {
        if(afterImageCooldownTimer < 0)
        {
            afterImageCooldownTimer = afterImageCooldown;
            GameObject newAfterImage = Instantiate(afterImagePrefab, transform.position, transform.rotation);
            newAfterImage.GetComponent<AfterImageFX>().SetupAfterImage(colorLooseRate, sr.sprite);
        }
    }
    public void MakeTransprent(bool _transprent)
    {
        if (_transprent)
            sr.color = Color.clear;
        else
            sr.color = Color.white;
    }

    public IEnumerator FlashFX()
    {
        // 切换到受击材质
        sr.material = hitMat;
        sr.color = Color.white;

        yield return new WaitForSeconds(flashDuration);

        // 恢复原始材质
        sr.material = originalMat;
        sr.color = Color.white;
    }


    public void CreateHitFx(Transform _target,bool _critical)
    {

        float zRotation = Random.Range(-90, 90);
        float xPosition = Random.Range(-.5f,.5f);
        float yPosition = Random.Range(-.5f,.5f);

        Vector3 hitFxRotation = new Vector3(0, 0, zRotation);
        GameObject hitPrefab = hitFX;

        if(_critical)
        {
            hitPrefab = criticalHitFX;
            float yRotation = 0;
            zRotation = Random.Range(-45,45);
            if (GetComponent<Entity>().facingDir == -1)
                yRotation = 180;

            hitFxRotation = new Vector3(0, yRotation, zRotation);
        }

        GameObject newHitFX = Instantiate(hitPrefab, _target.position+new Vector3(xPosition,yPosition), Quaternion.identity);

        newHitFX.transform.Rotate(hitFxRotation);

        Destroy(newHitFX, .5f);
    }

    public void PlayDustFX()
    {
        if(dustFX != null)
            dustFX.Play();
    }

}
