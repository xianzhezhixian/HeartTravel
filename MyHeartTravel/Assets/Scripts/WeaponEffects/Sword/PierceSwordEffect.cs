// PierceSwordEffect.cs
using UnityEngine;

[CreateAssetMenu(fileName = "Pierce Sword", menuName = "Data/Item effect/Sword/Pierce")]
public class PierceSwordEffect : SwordEffect
{
    [Header("´©´Ì²ÎÊý")]
    public int pierceAmount = 3;

    protected override SwordType GetSwordType() => SwordType.Pierce;

    protected override void SetupSpecialParameters(Sword controller)
    {
        controller.SetupPierce(pierceAmount);
    }
}