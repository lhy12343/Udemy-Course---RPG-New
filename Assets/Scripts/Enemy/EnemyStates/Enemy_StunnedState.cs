using UnityEngine;

/// <summary>
/// 敌人受击眩晕状态：暂时中断追击或攻击，并表现击退效果。
/// </summary>
public class Enemy_StunnedState : EnemyState
{
    private Enemy_VFX vfx;
    public Enemy_StunnedState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
        vfx = enemy.GetComponent<Enemy_VFX>();
    }

    public override void Enter()
    {
        base.Enter();


        vfx.PlayOnDamageVfx();
        vfx.EnableAttackAlert(false);
        enemy.EnableCounterWindow(false);

        // 每次受击都重新计算眩晕时间，保证状态持续时长一致。
        stateTimer = enemy.stunnedDuration;

        // 停掉之前普通攻击残留的击退协程，否则其到期清零速度会抹掉眩晕击退。
        enemy.StopKnockback();

        // 水平方向与敌人当前朝向相反，使其远离攻击来源；同时向上弹起强化受击反馈。
        rb.linearVelocity = new Vector2(enemy.stunnedVelocity.x * -enemy.facingDir, enemy.stunnedVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        // 眩晕结束后先回到待机，由常规检测逻辑决定下一步行动。
        if (stateTimer < 0)
            stateMachine.ChangeState(enemy.idleState);
    }
}
