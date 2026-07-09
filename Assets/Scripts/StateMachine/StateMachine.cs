using UnityEngine;

/// <summary>
/// 通用状态机，管理当前状态的切换、进入和退出
/// </summary>
public class StateMachine
{
    public EntityState currentState { get; private set; }

    public void Initialize(EntityState startingState)
    {
        currentState = startingState;
        currentState.Enter();
    }

    public void ChangeState(EntityState newState)
    {
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void UpdateActiveState()
    {
        currentState.Update();
    }
}
