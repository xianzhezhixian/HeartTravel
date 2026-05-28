using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ItemEffect : ScriptableObject
{
    [TextArea]
    public string effectDescription;
    //执行

    // 主动效果：需要玩家主动触发
    public virtual void ExecuteActiveEffect(Transform playerTransform)
    {
        // 默认空实现，主动效果需要重写
    }

    // 被动效果：攻击到敌人时自动触发
    public virtual void ExecutePassiveEffect(Transform enemyTransform)
    {
        // 默认空实现，被动效果需要重写
    }
}
