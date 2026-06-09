using UnityEngine;

public class EntityState // 创建一个抽象类，用于定义状态的基本结构和行为
{
    protected StateMachine stateMachine; // 创建一个状态机对象
    protected string stateName; // 定义一个状态名称的变量，可以在子类中设置具体的状态名称

    public EntityState(StateMachine stateMachine, string stateName) // 定义一个构造函数，接受一个状态机对象和一个状态名称作为参数
    {
        this.stateMachine = stateMachine; // 在构造函数中初始化状态机对象
        this.stateName = stateName; // 在构造函数中初始化状态名称
    }

    public virtual void Enter() // 定义一个虚拟方法，用于进入状态时的逻辑
    {
        Debug.Log("进入" + stateName + "状态");
    }

    public virtual void Update() // 定义一个虚拟方法，用于每帧更新状态时的逻辑
    {
        Debug.Log(stateName + "状态更新中...");
    }

    public virtual void Exit() // 定义一个虚拟方法，用于退出状态时的逻辑
    {
        Debug.Log("退出" + stateName + "状态");
    }

}
