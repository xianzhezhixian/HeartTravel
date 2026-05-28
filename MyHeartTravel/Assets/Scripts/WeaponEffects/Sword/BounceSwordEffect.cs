// BounceSwordEffect.cs
using UnityEngine;

[CreateAssetMenu(fileName = "Bounce Sword", menuName = "Data/Item effect/Sword/Bounce")]
public class BounceSwordEffect : SwordEffect
{
    [Header("µ¯Ìø²ÎÊý")]
    public int bounceAmount = 3;
    public float bounceSpeed = 15f;

    protected override SwordType GetSwordType() => SwordType.Bounce;

    protected override void SetupSpecialParameters(Sword controller)
    {
        controller.SetUpBounce(true, bounceAmount, bounceSpeed);
    }
}