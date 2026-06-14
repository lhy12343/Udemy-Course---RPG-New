using UnityEngine;

public abstract class EntityState // 创建一个抽象类，用于定义状态的基本结构和行为
{
    protected Player player; // 创建一个玩家对象
    protected StateMachine stateMachine; // 创建一个状态机对象
    protected string animBoolName; // 定义一个状态名称的变量，可以在子类中设置具体的状态名称

    protected Animator anim; // 定义一个动画对象
    protected Rigidbody2D rb; // 定义一个刚体对象
    protected PlayerInputSet input; // 定义一个输入对象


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
        anim.SetBool(animBoolName, true); // 在进入状态时，将动画参数设置为true
    }

    public virtual void Update() // 定义一个虚拟方法，用于每帧更新状态时的逻辑
    {
        anim.SetFloat("yVelocity", rb.linearVelocity.y); // 在每帧更新状态时，将动画参数"yVelocity"设置为刚体的垂直速度
    }

    public virtual void Exit() // 定义一个虚拟方法，用于退出状态时的逻辑
    {
        anim.SetBool(animBoolName, false); // 在退出状态时，将动画参数设置为false
    }

}
