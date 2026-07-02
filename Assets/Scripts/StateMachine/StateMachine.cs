using UnityEngine;

public class StateMachine // 这是状态机类，专门用来统一管理角色所有状态（待机、移动、攻击等）。
{
    public EntityState currentState { get; private set; } // 定义一个当前状态的变量

    public void Initialize(EntityState startingState) // 定义一个初始化方法，接受一个初始状态作为参数
    {
        currentState = startingState; // 将当前状态设置为初始状态
        currentState.Enter(); // 调用当前状态的进入方法
    }

    public void ChangeState(EntityState newState) // 定义一个切换状态的方法，接受一个新状态作为参数
    {
        currentState.Exit(); // 调用当前状态的退出方法
        currentState = newState; // 将当前状态设置为新状态
        currentState.Enter(); // 调用新状态的进入方法
    }

    public void UpdateActiveState() // 定义一个更新当前状态的方法
    {
        currentState.Update(); // 调用当前状态的更新方法
    }
}
