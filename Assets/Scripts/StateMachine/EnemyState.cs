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

    public override void Update()
    {
        base.Update();
        anim.SetFloat("moveAnimSpeedMultipller", enemy.moveAnimSpeedMultipller); // 设置动画参数"moveAnimSpeedMultipller"为敌人的移动动画速度乘数
    }
}
