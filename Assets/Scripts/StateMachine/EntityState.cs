using Unity.VisualScripting;
using UnityEngine;

public abstract class EntityState
{
    protected StateMachine stateMachine; // 创建一个状态机对象
    protected string animBoolName; // 定义一个状态名称的变量，可以在子类中设置具体的状态名称

    protected Animator anim; // 定义一个动画对象
    protected Rigidbody2D rb; // 定义一个刚体对象

    protected float stateTimer; // 定义一个状态计时器变量，用于跟踪状态持续的时间
    protected bool triggerCalled; // 创建一个布尔变量，用于记录是否已经调用过触发器

    public EntityState(StateMachine stateMachine, string animBoolName)
    {
        this.stateMachine = stateMachine; // 在构造函数中将状态机对象赋给当前状态对象
        this.animBoolName = animBoolName; // 在构造函数中将状态名称赋给当前状态对象
    }
    public virtual void Enter() // 定义一个虚拟方法，用于进入状态时的逻辑
    {
        anim.SetBool(animBoolName, true); // 在进入状态时，将动画参数设置为true
        triggerCalled = false; // 重置触发器调用状态
    }

    public virtual void Update() // 定义一个虚拟方法，用于每帧更新状态时的逻辑
    {
        stateTimer -= Time.deltaTime; // 在每帧更新状态时，减少状态计时器的值
        UpdateAnimationParameters(); // 调用更新动画参数的方法
    }

    public virtual void Exit() // 定义一个虚拟方法，用于退出状态时的逻辑
    {
        anim.SetBool(animBoolName, false); // 在退出状态时，将动画参数设置为false
    }

    public void AnimationTrigger() // 创建一个方法，用于调用动画触发器
    {
        triggerCalled = true; // 设置触发器调用状态为true
    }

    public virtual void UpdateAnimationParameters() // 定义一个虚拟方法，用于更新动画参数
    {
        
    }
}
