// RegularSwordEffect.cs
using UnityEngine;

[CreateAssetMenu(fileName = "Regular Sword", menuName = "Data/Item effect/Sword/Regular")]
public class RegularSwordEffect : SwordEffect
{
    protected override SwordType GetSwordType() => SwordType.Regular;

    protected override void SetupSpecialParameters(Sword controller)
    {
        // 普通剑不需要特殊设置
    }
}