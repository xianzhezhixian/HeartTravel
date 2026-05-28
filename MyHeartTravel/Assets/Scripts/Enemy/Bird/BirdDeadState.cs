using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdDeadState : EnemyState
{
    protected Enemy_Bird bird;
    private float deathTimer;

    public BirdDeadState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Bird _bird)
        : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.bird = _bird;
    }

    public override void Enter()
    {
        base.Enter();

        deathTimer = 3f; // 死亡动画持续时间

        // 死亡时坠落 - 恢复重力
        bird.rb.gravityScale = 3f;

        // 给一个随机的水平速度和向下的垂直速度
        float randomX = Random.Range(-2f, 2f);
        bird.SetVelocity(randomX, -8f);

        // 停止动画
        bird.anim.speed = 0;

        // 禁用碰撞器，防止继续与玩家交互
        bird.cd.enabled = false;

        // 禁用敌人脚本，但保持刚体模拟开启，这样重力才能起作用
        bird.enabled = false;

        //// 播放死亡音效
        //AudioManager.instance?.PlaySFX(3, bird.transform);
    }

    public override void Update()
    {
        base.Update();

        deathTimer -= Time.deltaTime;

        // 在死亡过程中，鸟会逐渐坠落
        if (deathTimer <= 0)
        {
            // 完全销毁物体
            GameObject.Destroy(bird.gameObject);
        }
    }
}