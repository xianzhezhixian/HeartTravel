using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyDrop : MonoBehaviour
{
    [Header("�������������ɵ���")]
    [SerializeField] private int minEnergyOrbs = 1;
    [SerializeField] private int maxEnergyOrbs = 3;

    [Header("�ŷ��ٶȣ��ɵ���")]
    [SerializeField] private float minSpeedX = -3f;
    [SerializeField] private float maxSpeedX = 3f;
    [SerializeField] private float minSpeedY = 3f;
    [SerializeField] private float maxSpeedY = 6f;

    [Header("����")]
    [SerializeField] private GameObject energyOrbPrefab;
    [SerializeField] private bool isBoss = false;

    // ��ͨ��������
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

    // BOSS ������
    public void DropEnergyOnHit()
    {
        if (energyOrbPrefab == null || !isBoss)
            return;

        if (Random.Range(0, 100) < 30)
        {
            SpawnOrb();
        }
    }

    // ���ɵ��������򣨹̶����� = 1��
    private void SpawnOrb()
    {
        GameObject orb = Instantiate(
            energyOrbPrefab,
            transform.position,
            Quaternion.identity
        );

        // ÿ���� = 1 ������
        orb.GetComponent<EnergyOrb>().Setup(1);

        // �ŷ��ٶ�
        Rigidbody2D rb = orb.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            float speedX = Random.Range(minSpeedX, maxSpeedX);
            float speedY = Random.Range(minSpeedY, maxSpeedY);
            rb.linearVelocity = new Vector2(speedX, speedY);
        }
    }
}
