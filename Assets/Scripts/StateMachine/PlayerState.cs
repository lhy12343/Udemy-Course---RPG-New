using UnityEngine;

public abstract class PlayerState : EntityState // 创建一个抽象类，继承自EntityState
{
    protected Player player; // 创建一个玩家对象
    protected PlayerInputSet input; // 定义一个输入对象




    // 定义一个构造函数，接受玩家对象、状态机对象和状态名称作为参数
    public PlayerState(Player player, StateMachine stateMachine, string animBoolName) : base(stateMachine, animBoolName)
    {
        this.player = player; // 在构造函数中初始化玩家对象

        anim = player.anim; // 在构造函数中获取玩家的动画组件并赋值给动画对象变量
        rb = player.rb; // 在构造函数中获取玩家的刚体组件并赋值给刚体对象变量
        input = player.input; // 在构造函数中获取玩家的输入对象并赋值给输入对象变量
    }
    public override void Update()
    {
        base.Update();

        if (input.Player.Dash.WasPressedThisFrame() && CanDash()) // 如果检测到玩家按下了冲刺输入并且可以进行冲刺
        {
            stateMachine.ChangeState(player.dashState); // 切换到冲刺状态
        }
    }

    public override void UpdateAnimationParameters() // 定义一个虚拟方法，用于更新动画参数
    {
        base.UpdateAnimationParameters();
        anim.SetFloat("yVelocity", rb.linearVelocity.y); // 在每帧更新状态时，将动画参数"yVelocity"设置为刚体的垂直速度
    }


    private bool CanDash() // 创建一个私有方法，用于检查是否可以进行冲刺
    {
        if (player.wallDetected) // 如果玩家正在接触墙壁
            return false;
        if (stateMachine.currentState == player.dashState) // 如果当前状态是冲刺状态
            return false;
        return true; // 返回true，表示可以进行冲刺
    }

}
