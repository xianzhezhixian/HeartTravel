using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightDeadState : EnemyState
{
    protected Enemy_Knight knight;
    private float deathTimer = 5f;

    public KnightDeadState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Knight _knight)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.knight = _knight;
    }

    public override void Enter()
    {
        base.Enter();

        // 停止移动
        knight.SetZeroVelocity();

        // 禁用碰撞器
        knight.cd.enabled = false;

        // 禁用脚本
        knight.enabled = false;

        // 播放死亡音效
        AudioManager.instance?.PlaySFX(3, knight.transform);
    }

    public override void Update()
    {
        base.Update();

        deathTimer -= Time.deltaTime;

        if (deathTimer <= 0)
        {
            // 销毁物体
            GameObject.Destroy(knight.gameObject);
        }
    }
}