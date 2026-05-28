using UnityEngine;

public enum SwordType
{
    Regular,
    Bounce,
    Pierce,
    Spin
}

public abstract class SwordEffect : ItemEffect, ISwordAimHandler
{

    [Header("特殊效果")]
    public bool timeStopUnlocked = false;
    public bool vulnerableUnlocked = false;
    [Header("剑基础参数")]
    public Vector2 launchForce = new Vector2(15, 15);
    public float swordGravity = 4f;
    public float freezeTimeDuration = 0.5f;
    public float returnSpeed = 12f;

    [Header("瞄准点参数")]
    public int numberOfDots = 10;
    public float spaceBetweenDots = 0.2f;

    [Header("剑预制体")]
    public GameObject swordPrefab;

    protected abstract SwordType GetSwordType();

    // 实现接口方法 - 修复抛物线计算
    public virtual Vector2 GetDotPosition(int index, Vector2 startPos, Vector2 direction, float force)
    {
        float t = index * spaceBetweenDots;

        // 标准抛物线公式
        Vector2 initialVelocity = new Vector2(direction.x * launchForce.x, direction.y * launchForce.y);
        Vector2 acceleration = new Vector2(0, Physics2D.gravity.y * swordGravity);
        Vector2 position = startPos + initialVelocity * t + 0.5f * acceleration * t * t;

        return position;
    }

    public override void ExecuteActiveEffect(Transform _playerTransform)
    {

        Player player = PlayerManager.instance.player;
        //// 播放音效
        //if (AudioManager.instance != null)
        //{
        //    AudioManager.instance.PlaySFX();
        //}
        GameObject swordObj = Instantiate(swordPrefab, _playerTransform.position, Quaternion.identity);
        Sword controller = swordObj.GetComponent<Sword>();

        Vector2 dir = CalculateDirection(_playerTransform);
        controller.SetupSword(dir, swordGravity, player, freezeTimeDuration, returnSpeed);
        SetupSpecialParameters(controller);

        player.AssignNewSword(swordObj);
    }

    protected virtual Vector2 CalculateDirection(Transform _playerTransform)
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = mousePos - (Vector2) _playerTransform.position;
        return new Vector2(dir.normalized.x * launchForce.x, dir.normalized.y * launchForce.y);
    }

    protected abstract void SetupSpecialParameters(Sword controller);
}