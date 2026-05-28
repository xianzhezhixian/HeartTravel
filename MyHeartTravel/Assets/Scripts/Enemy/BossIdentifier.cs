using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossIdentifier : MonoBehaviour
{
    [Header("BOSS 设置")]
    public string bossId;
    public string bossName;

    [Header("阶段设置")]
    public int phaseTransitionHealthPercent = 50; // 血量低于50%进入第二阶段
    public bool isInSecondPhase { get; private set; } = false;

    private EnemyStats enemyStats;

    [Header("门控制")]
    public Door[] bossDoors;  // BOSS房间的门
    private Enemy_Knight knight;

    private void Awake()
    {
        enemyStats = GetComponent<EnemyStats>();
        knight = GetComponent<Enemy_Knight>();
    }

    private void Start()
    {
        // 监听血量变化
        enemyStats.onEnemyHealthChanged += OnHealthChanged;
    }

    private void OnHealthChanged(int currentHealth, int maxHealth)
    {
        // 检查是否进入第二阶段
        float healthPercent = (float)currentHealth / maxHealth * 100f;

        if (healthPercent <= phaseTransitionHealthPercent && !isInSecondPhase)
        {
            isInSecondPhase = true;
            // 触发第二阶段转换
            if (knight != null)
            {
                knight.EnterSecondPhase();
            }
        }

        // 检查BOSS是否死亡
        if (currentHealth <= 0)
        {
            OpenBossDoors();
        }
    }

    private void OpenBossDoors()
    {
        // 打开所有BOSS房间的门
        if (bossDoors != null)
        {
            foreach (Door door in bossDoors)
            {
                if (door != null)
                {
                    door.OpenDoor();
                }
            }
        }
    }

    private void OnDestroy()
    {
        if (enemyStats != null)
        {
            enemyStats.onEnemyHealthChanged -= OnHealthChanged;
        }
    }
}