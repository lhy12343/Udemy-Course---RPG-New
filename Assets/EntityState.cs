using UnityEngine;

public abstract class EntityState // 创建一个抽象类，用于定义状态的基本结构和行为
{
    protected Player player; // 创建一个玩家对象
    protected StateMachine stateMachine; // 创建一个状态机对象
    protected string animBoolName; // 定义一个状态名称的变量，可以在子类中设置具体的状态名称

    protected Animator anim; // 定义一个动画对象
    protected Rigidbody2D rb; // 定义一个刚体对象
    protected PlayerInputSet input; // 定义一个输入对象

    protected float stateTimer; // 定义一个状态计时器变量，用于跟踪状态持续的时间
    protected bool triggerCalled; // 创建一个布尔变量，用于记录是否已经调用过触发器


    // 定义一个构造函数，接受玩家对象、状态机对象和状态名称作为参数
    public EntityState(Player player, StateMachine stateMachine, string animBoolName) 
    {
        this.player = player; // 在构造函数中初始化玩家对象
        this.stateMachine = stateMachine; // 在构造函数中初始化状态机对象
        this.animBoolName = animBoolName; // 在构造函数中初始化状态名称
        anim = player.anim; // 在构造函数中获取玩家的动画组件并赋值给动画对象变量
        rb = player.rb; // 在构造函数中获取玩家的刚体组件并赋值给刚体对象变量
        input = player.input; // 在构造函数中获取玩家的输入对象并赋值给输入对象变量
    }

    public virtual void Enter() // 定义一个虚拟方法，用于进入状态时的逻辑
    {
        anim.SetBool(animBoolName, true); // 在进入状态时，将动画参数设置为true3
        triggerCalled = false; // 重置触发器调用状态
    }

    public virtual void Update() // 定义一个虚拟方法，用于每帧更新状态时的逻辑
    {
        stateTimer -= Time.deltaTime; // 在每帧更新状态时，减少状态计时器的值
        anim.SetFloat("yVelocity", rb.linearVelocity.y); // 在每帧更新状态时，将动画参数"yVelocity"设置为刚体的垂直速度

        if (input.Player.Dash.WasPressedThisFrame() && CanDash()) // 如果检测到玩家按下了冲刺输入并且可以进行冲刺
        {
            stateMachine.ChangeState(player.dashState); // 切换到冲刺状态
        }
    }

    public virtual void Exit() // 定义一个虚拟方法，用于退出状态时的逻辑
    {
        anim.SetBool(animBoolName, false); // 在退出状态时，将动画参数设置为false
    }

    public void CallAnimationTrigger() // 创建一个方法，用于调用动画触发器
    {
        triggerCalled = true; // 设置触发器调用状态为true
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
