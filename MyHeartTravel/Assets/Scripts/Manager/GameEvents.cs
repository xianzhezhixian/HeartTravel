using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEvents : MonoBehaviour
{
    public static GameEvents instance;

    // 门被破坏事件
    public event Action<GameObject> OnDoorDestroyed;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void TriggerDoorDestroyed(GameObject door)
    {
        OnDoorDestroyed?.Invoke(door);
    }
}
