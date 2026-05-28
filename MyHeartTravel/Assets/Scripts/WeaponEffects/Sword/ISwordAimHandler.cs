using UnityEngine;

public interface ISwordAimHandler
{
    // 获取第 i 个点的世界坐标
    Vector2 GetDotPosition(int index, Vector2 startPos, Vector2 direction, float force);
}
