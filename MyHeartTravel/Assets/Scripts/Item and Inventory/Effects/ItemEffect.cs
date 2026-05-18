using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ItemEffect : ScriptableObject
{
    [TextArea]
    public string effectDescription;
    //执行
    public virtual void ExecuteEffect(Transform _enemyPosition)
    {
        Debug.Log("效果执行中");
    }
}
