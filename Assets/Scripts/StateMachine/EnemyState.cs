using UnityEngine;

/// <summary>
/// 敌人状态基类，持有 Enemy 引用，更新战斗和移动动画参数
/// </summary>
public class EnemyState : EntityState
{
    protected Enemy enemy;
    public EnemyState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.enemy = enemy;

        rb = enemy.rb;
        anim = enemy.anim;
        stats = enemy.stats;
    }


    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();

        float battleAnimSpeedMultiplier = enemy.battleMoveSpeed / enemy.moveSpeed;

        // 减速时用"未减速时的速度"驱动混合树：
        // 否则 xVelocity 从 ~1.4 掉到 0.28，混合树会跌到 0 阈值（待机动画），
        // 造成"边滑边播待机姿势"的抽搐感。走路动画本身的慢速由 anim.speed 负责。
        float animSpeed = Mathf.Abs(rb.linearVelocity.x);
        if (animSpeed > 0.01f && enemy.activeSlowMultiplier > 0.01f)
            animSpeed = animSpeed / enemy.activeSlowMultiplier;

        anim.SetFloat("battleAnimSpeedMultiplier", battleAnimSpeedMultiplier);
        anim.SetFloat("moveAnimSpeedMultiplier", enemy.moveAnimSpeedMultiplier);
        anim.SetFloat("xVelocity", Mathf.Sign(rb.linearVelocity.x) * animSpeed);
    }
}
