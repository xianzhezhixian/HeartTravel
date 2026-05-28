using UnityEngine;

public class BossRoomTrigger : MonoBehaviour
{
    [Header("BOSS房间设置")]
    [SerializeField] private Door[] doors;  // 需要关闭的门
    [SerializeField] private string playerTag = "Player";  // 玩家标签

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 检查是否是玩家
        if (other.CompareTag(playerTag))
        {
            Debug.Log("玩家进入BOSS房间！");

            // 关闭所有门
            if (doors != null)
            {
                foreach (Door door in doors)
                {
                    if (door != null)
                    {
                        door.CloseDoor();
                    }
                }
            }
        }
    }
}