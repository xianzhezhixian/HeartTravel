// SpinSwordEffect.cs
using UnityEngine;

[CreateAssetMenu(fileName = "Spin Sword", menuName = "Data/Item effect/Sword/Spin")]
public class SpinSwordEffect : SwordEffect
{
    [Header("Ðý×ª²ÎÊý")]
    public float maxTravelDistance = 7f;
    public float spinDuration = 2f;
    public float hitCooldown = 0.35f;

    protected override SwordType GetSwordType() => SwordType.Spin;

    protected override void SetupSpecialParameters(Sword controller)
    {
        controller.SetupSpin(true, maxTravelDistance, spinDuration, hitCooldown);
    }
}