using UnityEngine;

public class EnemyState : EntityState
{
    protected Enemy enemy; // 定义一个受保护的敌人对象变量
    public EnemyState(Enemy enemy, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.enemy = enemy; // 初始化敌人对象变量

        rb = enemy.rb; // 初始化刚体对象变量
        anim = enemy.anim; // 初始化动画对象变量
    }


    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();

        float battleAnimSpeedMultiplier = enemy.battleMoveSpeed / enemy.moveSpeed; // 计算战斗移动速度与普通移动速度的比值
        
        anim.SetFloat("battleAnimSpeedMultiplier", battleAnimSpeedMultiplier); // 设置动画参数"battleAnimSpeedMultiplier"为战斗移动速度与普通移动速度的比值
        anim.SetFloat("moveAnimSpeedMultiplier", enemy.moveAnimSpeedMultiplier); // 设置动画参数"moveAnimSpeedMultiplier"为敌人的移动动画速度乘数
        anim.SetFloat("xVelocity", rb.linearVelocity.x); // 设置动画参数"xVelocity"为刚体的X轴速度
    }
}
