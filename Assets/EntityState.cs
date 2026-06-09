using UnityEngine;

public class EntityState
{
    protected StateMachine stateMachine; // 创建一个状态机对象

    public EntityState(StateMachine stateMachine)
    {
        this.stateMachine = stateMachine; // 在构造函数中初始化状态机对象
    }

    public virtual void Enter() // 定义一个虚拟方法，用于进入状态时的逻辑
    {

    }

    public virtual void Update() // 定义一个虚拟方法，用于每帧更新状态时的逻辑
    {

    }

    public virtual void Exit() // 定义一个虚拟方法，用于退出状态时的逻辑
    {

    }

}
