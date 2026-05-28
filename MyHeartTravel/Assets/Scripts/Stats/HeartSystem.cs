using System;
using UnityEngine;

[System.Serializable]
public class HeartSystem
{
    public int maxHearts = 5;     // 最大心数
    public int currentHearts = 5; // 当前心数
    
    // 扣1颗心
    public bool LoseHeart()
    {
        if (currentHearts > 0)
        {
            currentHearts--;
            return currentHearts > 0; ;
        }
        return false; // 已死亡
    }

    // 加1颗心（不超过最大）
    public void GainHeart()
    {
        if (currentHearts < maxHearts)
        {
            currentHearts++;
        }
    }

    // 增加最大心数
    public void AddMaxHeart()
    {
        if (maxHearts < 9) // 最多9颗心
        {
            maxHearts++;
            currentHearts++; // 新心满血
        }
    }

    // 重置为满心
    public void ResetToFull()
    {
        currentHearts = maxHearts;
    }
}