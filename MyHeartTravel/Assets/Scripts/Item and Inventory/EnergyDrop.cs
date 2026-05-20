using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyDrop : MonoBehaviour
{
    [Header("能量球数量")]
    [SerializeField] private int minEnergyOrbs = 1;
    [SerializeField] private int maxEnergyOrbs = 3;

    [Header("能量球掉落速度")]
    [SerializeField] private float minSpeedX = -3f;
    [SerializeField] private float maxSpeedX = 3f;
    [SerializeField] private float minSpeedY = 3f;
    [SerializeField] private float maxSpeedY = 6f;

    [Header("能量球预制体")]
    [SerializeField] private GameObject energyOrbPrefab;
    [SerializeField] private bool isBoss = false;

    // 通过死亡掉落能量球
    public void DropEnergyOnDeath()
    {
        if (energyOrbPrefab == null)
            return;

        int orbCount = Random.Range(minEnergyOrbs, maxEnergyOrbs + 1);

        for (int i = 0; i < orbCount; i++)
        {
            SpawnOrb();
        }
    }

    // BOSS 受击掉落能量球
    public void DropEnergyOnHit()
    {
        if (energyOrbPrefab == null || !isBoss)
            return;

        if (Random.Range(0, 100) < 30)
        {
            SpawnOrb();
        }
    }

    // 生成能量球的方法，每生成的能量球 = 1 颗
    private void SpawnOrb()
    {
        GameObject orb = Instantiate(
            energyOrbPrefab,
            transform.position,
            Quaternion.identity
        );

        // 每个能量球 = 1 颗能量
        orb.GetComponent<EnergyOrb>().Setup(1);

        // 随机速度
        Rigidbody2D rb = orb.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            float speedX = Random.Range(minSpeedX, maxSpeedX);
            float speedY = Random.Range(minSpeedY, maxSpeedY);
            rb.linearVelocity = new Vector2(speedX, speedY);
        }
    }
}
